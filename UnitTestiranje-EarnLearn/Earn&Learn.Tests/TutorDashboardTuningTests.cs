using System.Data.Common;
using System.Diagnostics;
using System.Security.Claims;
using System.Text.Json;
using Earn_Learn.Controllers;
using Earn_Learn.Data;
using Earn_Learn.Enums;
using Earn_Learn.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Moq;

namespace Earn_Learn.Tests
{
    /// <summary>
    /// Code tuning i refaktoring metode TutorController.Dashboard():
    ///  1) provjera da sve verzije vraćaju isti rezultat kao original,
    ///  2) mjerenje vremena, alocirane memorije i broja SQL upita (kategorija "Benchmark").
    ///
    /// Koristi se SQLite (kao u aplikaciji), u memoriji, da disk ne utiče na mjerenje.
    /// Pokretanje mjerenja:
    ///   dotnet test -c Release --filter "TestCategory=Benchmark" --logger "console;verbosity=detailed"
    /// </summary>
    [TestClass]
    [DoNotParallelize]
    public class TutorDashboardTuningTests
    {
        public TestContext TestContext { get; set; } = null!;

        private static readonly (string Naziv, Func<TutorController, Task<IActionResult>> Pozovi)[] Verzije =
        {
            ("Dashboard  (original)", c => c.Dashboard()),
            ("Dashboard1 (tehnika 1)", c => c.Dashboard1()),
            ("Dashboard2 (tehnika 2)", c => c.Dashboard2()),
            ("Dashboard3 (tehnika 3)", c => c.Dashboard3()),
            ("Dashboard4 (tehnika 4)", c => c.Dashboard4()),
            ("Dashboard5 (refaktoring)", c => c.Dashboard5()),
        };

        // ---------- Pomoćne metode ----------

        private sealed class BrojacUpita : DbCommandInterceptor
        {
            public int Broj { get; private set; }

            public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
                DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
                CancellationToken cancellationToken = default)
            {
                Broj++;
                return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
            }
        }

        private static DbContextOptions<ApplicationDbContext> NapraviOpcije(
            SqliteConnection veza, params IInterceptor[] presretaci)
            => new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(veza)
                .AddInterceptors(presretaci)
                .Options;

        private static SqliteConnection NapraviBazu(IEnumerable<object> entiteti)
        {
            var veza = new SqliteConnection("Data Source=:memory:");
            veza.Open();
            using var baza = new ApplicationDbContext(NapraviOpcije(veza));
            baza.Database.EnsureCreated(); // ubacuje i 107 predmeta iz OnModelCreating
            baza.AddRange(entiteti);
            baza.SaveChanges();
            return veza;
        }

        private static TutorController NapraviController(Korisnik? prijavljeni, ApplicationDbContext baza)
        {
            var userManager = new Mock<UserManager<Korisnik>>(
                Mock.Of<IUserStore<Korisnik>>(), null!, null!, null!, null!, null!, null!, null!, null!);
            userManager.Setup(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(prijavljeni);

            var httpContext = new DefaultHttpContext();
            return new TutorController(userManager.Object, baza)
            {
                ControllerContext = new ControllerContext { HttpContext = httpContext },
                TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>())
            };
        }

        private static Korisnik NapraviKorisnika(string id, Uloga uloga, bool? verifikovan = null) => new()
        {
            Id = id,
            UserName = id,
            Ime = "Ime" + id,
            Prezime = "Prezime" + id,
            Uloga = uloga,
            VerifikovanTutor = verifikovan,
            BrojOdrzanihCasova = 7,
            ProsjecnaOcjena = 4.5,
            StanjeRacuna = 120
        };

        private static Termin NapraviTermin(int dana, int? idPredmeta, string idStudenta, string idTutora = "t1")
            => new() { idTutora = idTutora, idStudenta = idStudenta, idPredmeta = idPredmeta, datumIVrijeme = DateTime.Now.AddDays(dana) };

        /// <summary>Transakcije raspoređene po svim mjesecima, uključujući i one koje upit mora odbaciti.</summary>
        private static IEnumerable<Transakcija> NapraviTransakcije(int broj)
            => Enumerable.Range(0, broj).Select(i => new Transakcija
            {
                idTutora = i % 10 == 9 ? "drugi" : "t1",
                iznos = i % 10 == 8 ? -5 : 10.1 + i % 7,
                statusPlacanja = i % 10 == 7 ? StatusPlacanja.Vraceno : StatusPlacanja.Uspjesno,
                datumUplate = new DateTime(DateTime.Now.Year - (i % 10 == 6 ? 1 : 0), i % 12 + 1, i % 28 + 1)
            });

        /// <summary>Sve što metoda vraća ili upisuje u ViewBag, kao jedan string koji se može porediti.</summary>
        private static string Otisak(IActionResult rezultat, TutorController controller)
        {
            var dio = rezultat switch
            {
                RedirectToActionResult r => $"redirect:{r.ControllerName}/{r.ActionName}",
                ViewResult v => $"view:{v.ViewName}:{JsonSerializer.Serialize(v.Model)}",
                _ => rezultat.GetType().Name
            };
            return dio + "|" + JsonSerializer.Serialize(controller.ViewData.OrderBy(p => p.Key).ToList());
        }

        private static IEnumerable<(string Naziv, Korisnik? Prijavljeni, object[] Podaci)> Scenariji()
        {
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, true);
            var student = NapraviKorisnika("s1", Uloga.Student);
            object[] prazno = Array.Empty<object>();

            yield return ("nije prijavljen", null, prazno);
            yield return ("nije tutor", student, prazno);
            yield return ("čeka verifikaciju", NapraviKorisnika("t1", Uloga.Tutor, false), prazno);
            yield return ("bez podataka", tutor, prazno);
            yield return ("svi nullable podaci su null", new Korisnik { Id = "t1", Uloga = Uloga.Tutor, VerifikovanTutor = true }, prazno);
            yield return ("termin sa predmetom i studentom", tutor, new object[] { student, NapraviTermin(1, 1, "s1") });
            yield return ("termin bez predmeta i studenta", tutor, new object[] { NapraviTermin(1, null, "") });
            yield return ("nepostojeći predmet i student", tutor, new object[] { NapraviTermin(1, 9999, "obrisan") });
            yield return ("isti predmet i student u dva termina", tutor,
                new object[] { student, NapraviTermin(1, 1, "s1"), NapraviTermin(2, 1, "s1") });
            yield return ("prošli i tuđi termini", tutor,
                new object[] { student, NapraviTermin(-1, 1, "s1"), NapraviTermin(1, 1, "s1", "drugi") });
            yield return ("više od 10 termina", tutor,
                Enumerable.Range(1, 13).Select(i => (object)NapraviTermin(i, i, "")).ToArray());
            yield return ("200 transakcija", tutor, NapraviTransakcije(200).ToArray());
        }

        // =====================================================================
        // PROVJERA: nijedna verzija ne smije promijeniti ponašanje
        // =====================================================================

        [TestMethod]
        public async Task SveVerzije_VracajuIstiRezultatKaoOriginal()
        {
            foreach (var (naziv, prijavljeni, podaci) in Scenariji())
            {
                using var veza = NapraviBazu(podaci);
                string? original = null;

                foreach (var verzija in Verzije)
                {
                    using var baza = new ApplicationDbContext(NapraviOpcije(veza));
                    var controller = NapraviController(prijavljeni, baza);
                    var otisak = Otisak(await verzija.Pozovi(controller), controller);

                    original ??= otisak;
                    Assert.AreEqual(original, otisak, $"Scenarij '{naziv}': {verzija.Naziv} se razlikuje od originala.");
                }
            }
        }

        // =====================================================================
        // MJERENJE
        // Podaci: 10 termina sa različitim predmetima i studentima, 107 predmeta i 2000 transakcija.
        // Mjeri se samo poziv metode; priprema baze, konteksta i controllera nije uključena.
        // Verzije se pozivaju naizmjenično da bi smetnje sa računara jednako pogodile sve.
        // =====================================================================

        [TestMethod]
        [TestCategory("Benchmark")]
        public async Task Benchmark_Dashboard_VrijemeIMemorija()
        {
            const int zagrijavanje = 100;
            const int mjerenja = 1000;

            var podaci = Enumerable.Range(1, 10).SelectMany(i => new object[]
                {
                    NapraviKorisnika("s" + i, Uloga.Student),
                    NapraviTermin(i, i, "s" + i)
                })
                .Concat(NapraviTransakcije(2000));
            using var veza = NapraviBazu(podaci);
            var opcije = NapraviOpcije(veza);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, true);

            var vremena = Verzije.Select(_ => new List<double>()).ToArray();
            var memorija = Verzije.Select(_ => new List<long>()).ToArray();

            for (int i = 0; i < zagrijavanje + mjerenja; i++)
            {
                for (int k = 0; k < Verzije.Length; k++)
                {
                    int v = (i + k) % Verzije.Length;
                    using var baza = new ApplicationDbContext(opcije);
                    var controller = NapraviController(tutor, baza);

                    long memorijaPrije = GC.GetTotalAllocatedBytes(precise: true);
                    long pocetak = Stopwatch.GetTimestamp();
                    await Verzije[v].Pozovi(controller);
                    double ms = Stopwatch.GetElapsedTime(pocetak).TotalMilliseconds;
                    long alocirano = GC.GetTotalAllocatedBytes(precise: true) - memorijaPrije;

                    if (i >= zagrijavanje)
                    {
                        vremena[v].Add(ms);
                        memorija[v].Add(alocirano);
                    }
                }
            }

            TestContext.WriteLine($"Broj mjerenja po verziji: {mjerenja} (prije toga {zagrijavanje} zagrijavanja)");
            TestContext.WriteLine("| Verzija | Prosjek (ms) | Medijan (ms) | Memorija (KB) | SQL upita |");
            TestContext.WriteLine("| :--- | :---: | :---: | :---: | :---: |");
            for (int v = 0; v < Verzije.Length; v++)
            {
                var brojac = new BrojacUpita();
                using var baza = new ApplicationDbContext(NapraviOpcije(veza, brojac));
                await Verzije[v].Pozovi(NapraviController(tutor, baza));

                double medijan = vremena[v].Order().ElementAt(mjerenja / 2);
                TestContext.WriteLine($"| {Verzije[v].Naziv} | {vremena[v].Average():F3} | {medijan:F3} | " +
                    $"{memorija[v].Average() / 1024:F1} | {brojac.Broj} |");
            }
        }
    }
}
