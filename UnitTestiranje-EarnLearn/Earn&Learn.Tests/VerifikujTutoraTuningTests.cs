using System.Diagnostics;
using System.Text.Json;
using Earn_Learn.Controllers;
using Earn_Learn.Data;
using Earn_Learn.Enums;
using Earn_Learn.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Earn_Learn.Tests
{
    /// <summary>
    /// Code tuning metode VerifikujTutora:
    ///  1) provjera da sve verzije (original, 1, 2, 3, 4 - refaktoring) daju identično ponašanje,
    ///  2) mjerenje vremena i alocirane memorije (kategorija "Benchmark").
    ///
    /// Benchmark se pokreće zasebno, u Release konfiguraciji:
    ///   dotnet test -c Release --filter "TestCategory=Benchmark" --logger "console;verbosity=detailed"
    /// </summary>
    [TestClass]
    [DoNotParallelize]
    public class VerifikujTutoraTuningTests
    {
        public TestContext TestContext { get; set; } = null!;

        private delegate Task<IActionResult> Verzija(SystemManagerController controller, string id);

        private static readonly (string Naziv, Verzija Poziv)[] Verzije =
        {
            ("0. Baseline  VerifikujTutora ", (c, id) => c.VerifikujTutora(id)),
            ("1. Tehnika 1 VerifikujTutora1", (c, id) => c.VerifikujTutora1(id)),
            ("2. Tehnika 2 VerifikujTutora2", (c, id) => c.VerifikujTutora2(id)),
            ("3. Tehnika 3 VerifikujTutora3", (c, id) => c.VerifikujTutora3(id)),
            ("4. Refaktoring VerifikujTutora4", (c, id) => c.VerifikujTutora4(id)),
        };

        // ---------- Pomoćne metode ----------

        private static SystemManagerController NapraviController(string id, Korisnik? korisnik, ApplicationDbContext baza)
        {
            var store = new Mock<IUserStore<Korisnik>>();
            var userManager = new Mock<UserManager<Korisnik>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
            userManager.Setup(m => m.FindByIdAsync(id)).ReturnsAsync(korisnik);
            userManager.Setup(m => m.UpdateAsync(It.IsAny<Korisnik>())).ReturnsAsync(IdentityResult.Success);

            var httpContext = new DefaultHttpContext();
            return new SystemManagerController(userManager.Object, baza)
            {
                ControllerContext = new ControllerContext { HttpContext = httpContext },
                TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>())
            };
        }

        private static DbContextOptions<ApplicationDbContext> NapraviOpcije()
        {
            return new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
        }

        private static Korisnik NapraviTutora(Uloga uloga, string json, int? pojedinacni)
        {
            return new Korisnik
            {
                Id = "t1",
                UserName = "t1",
                Ime = "Amar",
                Prezime = "Hodžić",
                Email = "t1@test.ba",
                Uloga = uloga,
                PredmetiNaCekanjuJson = json,
                PredmetNaCekanjaId = pojedinacni
            };
        }

        private static void Ubaci(DbContextOptions<ApplicationDbContext> opcije, IEnumerable<KorisnikPredmet> veze)
        {
            using var baza = new ApplicationDbContext(opcije);
            baza.KorisnikPredmet.AddRange(veze);
            baza.SaveChanges();
        }

        private sealed record Scenarij(
            string Naziv, Uloga Uloga, string Json, int? Pojedinacni, int[] PostojeciPredmeti, int[] PredmetiDrugihKorisnika);

        private sealed record Ishod(string Tip, string? Poruka, string BazaNakon, string? JsonNakon, int? PojedinacniNakon);

        private static async Task<Ishod> Izvrsi(Verzija verzija, Scenarij s)
        {
            var opcije = NapraviOpcije();
            Ubaci(opcije,
                s.PostojeciPredmeti.Select(p => new KorisnikPredmet { idKorisnika = "t1", idPredmeta = p })
                    .Concat(s.PredmetiDrugihKorisnika.Select((p, i) => new KorisnikPredmet { idKorisnika = "drugi" + i, idPredmeta = p })));

            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviTutora(s.Uloga, s.Json, s.Pojedinacni);
            var controller = NapraviController("t1", tutor, baza);

            var rezultat = await verzija(controller, "t1");

            using var provjera = new ApplicationDbContext(opcije);
            var redovi = provjera.KorisnikPredmet.AsEnumerable()
                .OrderBy(kp => kp.idKorisnika).ThenBy(kp => kp.idPredmeta)
                .Select(kp => kp.idKorisnika + ":" + kp.idPredmeta);
            var tip = rezultat is RedirectToActionResult r ? "Redirect:" + r.ActionName : rezultat.GetType().Name;

            return new Ishod(tip, controller.TempData["Uspjeh"] as string, string.Join(",", redovi),
                tutor.PredmetiNaCekanjuJson, tutor.PredmetNaCekanjaId);
        }

        private static IEnumerable<Scenarij> Scenariji()
        {
            var sviIdovi = Enumerable.Range(1, 60).ToArray();
            yield return new("tutor ne postoji / nije tutor", Uloga.Student, "[1]", null, Array.Empty<int>(), Array.Empty<int>());
            yield return new("prazan niz", Uloga.Tutor, "[]", null, Array.Empty<int>(), Array.Empty<int>());
            yield return new("json null", Uloga.Tutor, null!, null, Array.Empty<int>(), Array.Empty<int>());
            yield return new("json prazan string", Uloga.Tutor, "", null, Array.Empty<int>(), Array.Empty<int>());
            yield return new("json tekst null", Uloga.Tutor, "null", null, Array.Empty<int>(), Array.Empty<int>());
            yield return new("lista s razmakom", Uloga.Tutor, "[ ]", null, Array.Empty<int>(), Array.Empty<int>());
            yield return new("jedan novi u listi", Uloga.Tutor, "[1]", null, Array.Empty<int>(), Array.Empty<int>());
            yield return new("jedan postojeci u listi", Uloga.Tutor, "[1]", null, new[] { 1 }, Array.Empty<int>());
            yield return new("novi pojedinacni", Uloga.Tutor, "[]", 5, Array.Empty<int>(), Array.Empty<int>());
            yield return new("postojeci pojedinacni", Uloga.Tutor, "[]", 5, new[] { 5 }, Array.Empty<int>());
            yield return new("novi u listi + novi pojedinacni", Uloga.Tutor, "[2]", 5, Array.Empty<int>(), Array.Empty<int>());
            yield return new("mijesano [1,2,3], ima 1", Uloga.Tutor, "[1,2,3]", null, new[] { 1 }, Array.Empty<int>());
            yield return new("isti predmet kod drugog korisnika", Uloga.Tutor, "[1]", 5, Array.Empty<int>(), new[] { 1, 5 });
            yield return new("tutor ima drugi predmet", Uloga.Tutor, "[1]", 5, new[] { 2, 6 }, Array.Empty<int>());
            yield return new("velika lista, parni vec postoje + pojedinacni",
                Uloga.Tutor, JsonSerializer.Serialize(sviIdovi), 61,
                sviIdovi.Where(i => i % 2 == 0).ToArray(), new[] { 1, 2, 3 });
        }

        // =====================================================================
        // PARITET: tuning ne smije mijenjati ponašanje metode
        // =====================================================================

        [TestMethod]
        public async Task Tuning_SveVerzijeDajuIdenticanRezultatKaoOriginal()
        {
            foreach (var scenarij in Scenariji())
            {
                var original = await Izvrsi(Verzije[0].Poziv, scenarij);

                for (int i = 1; i < Verzije.Length; i++)
                {
                    var tuniran = await Izvrsi(Verzije[i].Poziv, scenarij);

                    Assert.AreEqual(original, tuniran,
                        $"Scenarij '{scenarij.Naziv}': {Verzije[i].Naziv.Trim()} se razlikuje od originala.");
                }
            }
        }

        // =====================================================================
        // MJERENJE: vrijeme izvršavanja i alocirana memorija
        // Scenarij: 200 predmeta u listi, tutor već ima 100 (parni), u bazi još 500
        // veza drugih korisnika, plus jedan pojedinačni predmet.
        // Priprema (kreiranje baze, seed) NIJE uključena u mjerenje - mjeri se samo poziv metode.
        // Verzije se u svakoj iteraciji izvršavaju naizmjenično da bi sistemski šum
        // (GC, frekvencija procesora) podjednako utjecao na sve.
        // =====================================================================

        [TestMethod]
        [TestCategory("Benchmark")]
        public async Task Benchmark_VerifikujTutora_VrijemeIMemorija()
        {
            const int zagrijavanje = 30;
            const int mjerenja = 300;

            var ids = Enumerable.Range(1, 200).ToArray();
            var scenarij = new Scenarij("benchmark", Uloga.Tutor, JsonSerializer.Serialize(ids), 300,
                ids.Where(i => i % 2 == 0).ToArray(), Enumerable.Range(1, 500).ToArray());

            var vremena = Verzije.Select(_ => new List<double>()).ToArray();
            var memorija = Verzije.Select(_ => new List<long>()).ToArray();

            for (int iteracija = 0; iteracija < zagrijavanje + mjerenja; iteracija++)
            {
                for (int v = 0; v < Verzije.Length; v++)
                {
                    int redoslijed = (v + iteracija) % Verzije.Length; // rotacija redoslijeda
                    var opcije = NapraviOpcije();
                    Ubaci(opcije,
                        scenarij.PostojeciPredmeti.Select(p => new KorisnikPredmet { idKorisnika = "t1", idPredmeta = p })
                            .Concat(scenarij.PredmetiDrugihKorisnika.Select((p, i) => new KorisnikPredmet { idKorisnika = "drugi" + i, idPredmeta = p })));

                    using var baza = new ApplicationDbContext(opcije);
                    var tutor = NapraviTutora(scenarij.Uloga, scenarij.Json, scenarij.Pojedinacni);
                    var controller = NapraviController("t1", tutor, baza);

                    long prije = GC.GetTotalAllocatedBytes(precise: true);
                    long start = Stopwatch.GetTimestamp();
                    await Verzije[redoslijed].Poziv(controller, "t1");
                    long kraj = Stopwatch.GetTimestamp();
                    long poslije = GC.GetTotalAllocatedBytes(precise: true);

                    if (iteracija >= zagrijavanje)
                    {
                        vremena[redoslijed].Add(Stopwatch.GetElapsedTime(start, kraj).TotalMilliseconds);
                        memorija[redoslijed].Add(poslije - prije);
                    }
                }
            }

            TestContext.WriteLine($"Mjerenja: {mjerenja} (uz {zagrijavanje} zagrijavanja), predmeta u listi: {ids.Length}");
            TestContext.WriteLine("| Verzija | Srednje vrijeme (ms) | Medijan (ms) | Srednja alocirana memorija (KB) |");
            TestContext.WriteLine("| :--- | :---: | :---: | :---: |");
            for (int v = 0; v < Verzije.Length; v++)
            {
                var sortirano = vremena[v].OrderBy(x => x).ToList();
                double medijan = sortirano[sortirano.Count / 2];
                TestContext.WriteLine(
                    $"| {Verzije[v].Naziv} | {vremena[v].Average():F3} | {medijan:F3} | {memorija[v].Average() / 1024.0:F1} |");
            }

            Assert.AreEqual(mjerenja, vremena[0].Count);
        }
    }
}
