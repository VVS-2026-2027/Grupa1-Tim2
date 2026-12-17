using Earn_Learn.Controllers;
using Earn_Learn.Data;
using Earn_Learn.Enums;
using Earn_Learn.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Diagnostics;
using System.Globalization;
using System.Security.Claims;
using System.Text;

namespace Earn_Learn.Tests
{
    /// <summary>
    /// Zajedničke pomoćne metode za testove code tuning-a metode OdaberiTermin.
    /// Verzija 1 = originalna metoda, verzije 2, 3 i 4 = metode nakon pojedinih tehnika code tuning-a,
    /// verzije 5, 6 i 7 = metode nakon pojedinih iteracija refaktoringa.
    /// </summary>
    internal static class TuningPomocne
    {
        public const string IdTutora = "tutor1";

        public static Mock<UserManager<Korisnik>> UserManagerSaKorisnikom(Korisnik? korisnik)
        {
            var store = new Mock<IUserStore<Korisnik>>();
            var userManager = new Mock<UserManager<Korisnik>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
            userManager.Setup(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(korisnik);
            return userManager;
        }

        public static Korisnik NapraviKorisnika(string id, Uloga uloga)
        {
            return new Korisnik { Id = id, UserName = id, Ime = id, Prezime = "Test", Uloga = uloga };
        }

        public static DbContextOptions<ApplicationDbContext> NovaBaza()
        {
            return new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
        }

        /// <summary>
        /// Puni bazu: jedan valjan tutor, brojPredmeta predmeta i brojTermina slobodnih budućih termina.
        /// Raspodjela termina: svaki 10. nema predmet, svaki 13. ima nepostojeći predmet,
        /// ostali su ravnomjerno raspoređeni na postojeće predmete.
        /// </summary>
        public static void Popuni(ApplicationDbContext baza, int brojTermina, int brojPredmeta)
        {
            baza.Users.Add(NapraviKorisnika(IdTutora, Uloga.Tutor));
            for (int p = 1; p <= brojPredmeta; p++)
                baza.Predmet.Add(new Predmet { id = p, naziv = "Predmet " + p });

            for (int i = 1; i <= brojTermina; i++)
            {
                int? idPredmeta = i % 10 == 0 ? null
                                : i % 13 == 0 ? 9999
                                : (i % brojPredmeta) + 1;
                baza.Termin.Add(new Termin
                {
                    id = i,
                    idTutora = IdTutora,
                    status = StatusTermina.Slobodan,
                    datumIVrijeme = DateTime.Now.AddDays(1).AddMinutes(i),
                    idPredmeta = idPredmeta
                });
            }
            baza.SaveChanges();
        }

        public static StudentController NapraviController(UserManager<Korisnik> userManager, ApplicationDbContext baza)
        {
            return new StudentController(userManager, baza)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
            };
        }

        public static Task<IActionResult> Pozovi(StudentController controller, int verzija, string tutorId)
        {
            return verzija switch
            {
                1 => controller.OdaberiTermin(tutorId),
                2 => controller.OdaberiTermin2(tutorId),
                3 => controller.OdaberiTermin3(tutorId),
                4 => controller.OdaberiTermin4(tutorId),
                5 => controller.OdaberiTermin5(tutorId),
                6 => controller.OdaberiTermin6(tutorId),
                7 => controller.OdaberiTermin7(tutorId),
                _ => throw new ArgumentOutOfRangeException(nameof(verzija))
            };
        }

        public static Dictionary<int, string> Rjecnik(StudentController controller)
        {
            return (Dictionary<int, string>)controller.ViewData["TerminPredmeti"]!;
        }
    }

    /// <summary>
    /// Provjera da code tuning i refaktoring NISU promijenili ponašanje: svaka verzija mora dati
    /// isti rezultat kao originalna metoda za iste ulazne podatke.
    /// </summary>
    [TestClass]
    public class StudentControllerOdaberiTerminTuningTests
    {
        // Slučaj: 30 termina (s predmetom, bez predmeta i s nepostojećim predmetom) - svaka tunirana i refaktorisana verzija
        // mora vratiti iste termine istim redoslijedom i isti rječnik id termina -> naziv predmeta.
        [TestMethod]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        [DataRow(5)]
        [DataRow(6)]
        [DataRow(7)]
        public async Task Verzija_MjesaniPodaci_IstiRezultatKaoOriginal(int verzija)
        {
            var opcijeOriginal = TuningPomocne.NovaBaza();
            var opcijeTunirana = TuningPomocne.NovaBaza();
            using var bazaOriginal = new ApplicationDbContext(opcijeOriginal);
            using var bazaTunirana = new ApplicationDbContext(opcijeTunirana);
            TuningPomocne.Popuni(bazaOriginal, 30, 7);
            TuningPomocne.Popuni(bazaTunirana, 30, 7);
            var student = TuningPomocne.NapraviKorisnika("student1", Uloga.Student);
            var userManager = TuningPomocne.UserManagerSaKorisnikom(student).Object;
            var controllerOriginal = TuningPomocne.NapraviController(userManager, bazaOriginal);
            var controllerTunirana = TuningPomocne.NapraviController(userManager, bazaTunirana);

            var original = await TuningPomocne.Pozovi(controllerOriginal, 1, TuningPomocne.IdTutora) as ViewResult;
            var tunirana = await TuningPomocne.Pozovi(controllerTunirana, verzija, TuningPomocne.IdTutora) as ViewResult;

            Assert.IsNotNull(original);
            Assert.IsNotNull(tunirana);
            Assert.AreEqual(original.ViewName, tunirana.ViewName);
            var idOriginal = ((List<Termin>)original.Model!).Select(t => t.id).ToList();
            var idTunirana = ((List<Termin>)tunirana.Model!).Select(t => t.id).ToList();
            CollectionAssert.AreEqual(idOriginal, idTunirana);
            var rjecnikOriginal = TuningPomocne.Rjecnik(controllerOriginal).OrderBy(x => x.Key).ToList();
            var rjecnikTunirana = TuningPomocne.Rjecnik(controllerTunirana).OrderBy(x => x.Key).ToList();
            CollectionAssert.AreEqual(rjecnikOriginal, rjecnikTunirana);
            Assert.AreEqual(
                ((Korisnik)controllerOriginal.ViewData["Tutor"]!).Id,
                ((Korisnik)controllerTunirana.ViewData["Tutor"]!).Id);
        }

        // Slučaj: tutor postoji, ali nema nijedan termin (petlja se ne izvršava) - prazan model i prazan rječnik.
        [TestMethod]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        [DataRow(5)]
        [DataRow(6)]
        [DataRow(7)]
        public async Task Verzija_BezTermina_PrazanRezultat(int verzija)
        {
            using var baza = new ApplicationDbContext(TuningPomocne.NovaBaza());
            TuningPomocne.Popuni(baza, 0, 3);
            var student = TuningPomocne.NapraviKorisnika("student1", Uloga.Student);
            var controller = TuningPomocne.NapraviController(
                TuningPomocne.UserManagerSaKorisnikom(student).Object, baza);

            var result = await TuningPomocne.Pozovi(controller, verzija, TuningPomocne.IdTutora) as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsEmpty((List<Termin>)result.Model!);
            Assert.IsEmpty(TuningPomocne.Rjecnik(controller));
        }

        // Slučaj: anonimni korisnik - svaka verzija mora vratiti pogled "PristupOdbijen".
        [TestMethod]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        [DataRow(5)]
        [DataRow(6)]
        [DataRow(7)]
        public async Task Verzija_AnonimniKorisnik_VracaPristupOdbijen(int verzija)
        {
            using var baza = new ApplicationDbContext(TuningPomocne.NovaBaza());
            var controller = TuningPomocne.NapraviController(
                TuningPomocne.UserManagerSaKorisnikom(null).Object, baza);

            var result = await TuningPomocne.Pozovi(controller, verzija, TuningPomocne.IdTutora) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("PristupOdbijen", result.ViewName);
        }

        // Slučaj: tutor ne postoji - svaka verzija mora vratiti NotFound.
        [TestMethod]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        [DataRow(5)]
        [DataRow(6)]
        [DataRow(7)]
        public async Task Verzija_NepostojeciTutor_VracaNotFound(int verzija)
        {
            using var baza = new ApplicationDbContext(TuningPomocne.NovaBaza());
            var student = TuningPomocne.NapraviKorisnika("student1", Uloga.Student);
            var controller = TuningPomocne.NapraviController(
                TuningPomocne.UserManagerSaKorisnikom(student).Object, baza);

            var result = await TuningPomocne.Pozovi(controller, verzija, "nepostojeci") as NotFoundResult;

            Assert.IsNotNull(result);
        }
    }

    /// <summary>
    /// Mjerenje vremena izvršavanja i alocirane memorije. Rezultati se ispisuju u izlaz testa
    /// (Test Explorer -> klik na test -> "Output") i snimaju u fajl pored test biblioteke.
    /// </summary>
    [TestClass]
    public class StudentControllerOdaberiTerminBenchmarkTests
    {
        private const int BrojTermina = 100;
        private const int BrojPredmeta = 20;
        private const int Zagrijavanje = 30;     // poziva po verziji prije mjerenja (JIT, keš upita)
        private const int BrojSerija = 10;       // svaka serija mjeri sve verzije, redoslijed se rotira
        private const int PozivaPoSeriji = 100;  // ukupno 1000 poziva po verziji

        public TestContext TestContext { get; set; } = null!;

        // Svaki poziv koristi NOVI DbContext nad istom bazom, kao što bi svaki web zahtjev dobio svoj kontekst.
        private static async Task<IActionResult> JedanPoziv(
            DbContextOptions<ApplicationDbContext> opcije, UserManager<Korisnik> userManager, int verzija)
        {
            using var baza = new ApplicationDbContext(opcije);
            var controller = TuningPomocne.NapraviController(userManager, baza);
            return await TuningPomocne.Pozovi(controller, verzija, TuningPomocne.IdTutora);
        }

        // Code tuning: original i verzije 2, 3 i 4.
        [TestMethod]
        [TestCategory("Benchmark")]
        public Task Benchmark_OriginalIVerzije2Do4()
        {
            return Izmjeri(
                new[] { 1, 2, 3, 4 },
                new[] { "OdaberiTermin (original)", "OdaberiTermin2 (batching)",
                        "OdaberiTermin3 (+ AsNoTracking)", "OdaberiTermin4 (+ projekcija)" },
                "benchmark_rezultati.md");
        }

        // Refaktoring: original, najbrža tunirana verzija (3) i verzije 5, 6 i 7.
        [TestMethod]
        [TestCategory("Benchmark")]
        public Task Benchmark_Tuning3IRefaktoring()
        {
            return Izmjeri(
                new[] { 1, 3, 5, 6, 7 },
                new[] { "OdaberiTermin (original)", "OdaberiTermin3 (tuning)",
                        "OdaberiTermin5 (refaktoring 1)", "OdaberiTermin6 (refaktoring 2)",
                        "OdaberiTermin7 (refaktoring 3)" },
                "benchmark_refaktoring.md");
        }

        private async Task Izmjeri(int[] verzije, string[] imena, string nazivFajla)
        {
            var opcije = TuningPomocne.NovaBaza();
            using (var seed = new ApplicationDbContext(opcije))
                TuningPomocne.Popuni(seed, BrojTermina, BrojPredmeta);
            var student = TuningPomocne.NapraviKorisnika("student1", Uloga.Student);
            var userManager = TuningPomocne.UserManagerSaKorisnikom(student).Object;

            // Zagrijavanje + provjera da svaka verzija vraća pogled s očekivanim brojem termina
            foreach (var v in verzije)
            {
                IActionResult? zadnji = null;
                for (int i = 0; i < Zagrijavanje; i++)
                    zadnji = await JedanPoziv(opcije, userManager, v);
                var pogled = zadnji as ViewResult;
                Assert.IsNotNull(pogled);
                Assert.HasCount(BrojTermina, (List<Termin>)pogled.Model!);
            }

            var ticks = new long[verzije.Length];
            var bajtovi = new long[verzije.Length];

            for (int serija = 0; serija < BrojSerija; serija++)
            {
                for (int k = 0; k < verzije.Length; k++)
                {
                    int idx = (k + serija) % verzije.Length;   // rotacija redoslijeda smanjuje uticaj redoslijeda
                    int v = verzije[idx];
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();

                    long alociranoPrije = GC.GetTotalAllocatedBytes(true);
                    long start = Stopwatch.GetTimestamp();
                    for (int i = 0; i < PozivaPoSeriji; i++)
                        await JedanPoziv(opcije, userManager, v);
                    ticks[idx] += Stopwatch.GetTimestamp() - start;
                    bajtovi[idx] += GC.GetTotalAllocatedBytes(true) - alociranoPrije;
                }
            }

            int ukupnoPoziva = BrojSerija * PozivaPoSeriji;
            var sb = new StringBuilder();
            sb.AppendLine($"Opterećenje: {BrojTermina} termina, {BrojPredmeta} predmeta, {ukupnoPoziva} poziva po verziji.");
            sb.AppendLine();
            sb.AppendLine("| Verzija | Ukupno (ms) | Po pozivu (µs) | Alocirano po pozivu (KB) |");
            sb.AppendLine("|---|---|---|---|");
            for (int idx = 0; idx < verzije.Length; idx++)
            {
                double ukupnoMs = ticks[idx] * 1000.0 / Stopwatch.Frequency;
                double poPozivuUs = ukupnoMs * 1000.0 / ukupnoPoziva;
                double poPozivuKb = bajtovi[idx] / 1024.0 / ukupnoPoziva;
                sb.AppendLine(string.Create(CultureInfo.InvariantCulture,
                    $"| {imena[idx]} | {ukupnoMs:F1} | {poPozivuUs:F1} | {poPozivuKb:F1} |"));
            }

            string tekst = sb.ToString();
            TestContext.WriteLine(tekst);
            string putanja = Path.Combine(AppContext.BaseDirectory, nazivFajla);
            File.WriteAllText(putanja, tekst);
            TestContext.WriteLine("Rezultati su snimljeni u: " + putanja);
        }
    }
}