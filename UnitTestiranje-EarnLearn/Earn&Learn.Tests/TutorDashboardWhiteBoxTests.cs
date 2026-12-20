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
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Earn_Learn.Tests
{
    /// <summary>
    /// White-box testovi metode TutorController.Dashboard().
    /// Brojevi čvorova odgovaraju kontrolnom grafu iz izvještaja HanaHodzic.md.
    /// </summary>
    [TestClass]
    public class TutorDashboardWhiteBoxTests
    {
        private static readonly DateTime Sada = DateTime.Now;
        private static readonly int DrugiMjesec = Sada.Month == 1 ? 2 : 1;

        // ---------- Pomoćne metode ----------

        private static DbContextOptions<ApplicationDbContext> NapraviBazu(params object[] entiteti)
        {
            var opcije = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            using var baza = new ApplicationDbContext(opcije);
            baza.AddRange(entiteti);
            baza.SaveChanges();
            return opcije;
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

        private static Korisnik NapraviTutora(bool? verifikovan = true) => new()
        {
            Id = "t1",
            UserName = "t1",
            Ime = "Amar",
            Prezime = "Hodžić",
            Uloga = Uloga.Tutor,
            VerifikovanTutor = verifikovan
        };

        private static Korisnik NapraviStudenta() => new()
        {
            Id = "s1",
            UserName = "s1",
            Ime = "Lejla",
            Prezime = "Begić",
            Uloga = Uloga.Student
        };

        private static Predmet NapraviPredmet() => new() { id = 1, naziv = "Matematika" };

        private static Termin NapraviTermin(int dana = 1, int? idPredmeta = null, string idStudenta = "", string idTutora = "t1")
            => new() { idTutora = idTutora, idStudenta = idStudenta, idPredmeta = idPredmeta, datumIVrijeme = Sada.AddDays(dana) };

        private static Transakcija NapraviTransakciju(double iznos, DateTime datum,
            string idTutora = "t1", StatusPlacanja status = StatusPlacanja.Uspjesno)
            => new() { idTutora = idTutora, iznos = iznos, datumUplate = datum, statusPlacanja = status };

        private static async Task<(TutorDashboardViewModel Model, dynamic ViewBag)> IzvrsiDoKraja(
            Korisnik tutor, params object[] entiteti)
        {
            using var baza = new ApplicationDbContext(NapraviBazu(entiteti));
            var controller = NapraviController(tutor, baza);

            var rezultat = await controller.Dashboard() as ViewResult;

            Assert.IsNotNull(rezultat);
            Assert.IsNull(rezultat.ViewName);
            var model = rezultat.Model as TutorDashboardViewModel;
            Assert.IsNotNull(model);
            return (model, controller.ViewBag);
        }

        // =====================================================================
        // PATH COVERAGE - bazni skup nezavisnih putanja (P1 - P8).
        // Putanja P9 (grana 19 -> 21, netačan drugi if za ulogu) nije izvodiva.
        // Ovih 8 testova ujedno daje statement i branch coverage.
        // =====================================================================

        // Tehnika: path, statement, branch; MCDC i condition za uslov (A || B)
        // Slučaj: P1 (1-3-22), A = user == null je tačno, B se ne računa
        [TestMethod]
        public async Task Dashboard_P1_KorisnikNijePrijavljen_PreusmjeravaNaPocetnu()
        {
            using var baza = new ApplicationDbContext(NapraviBazu());

            var rezultat = await NapraviController(null, baza).Dashboard() as RedirectToActionResult;

            Assert.IsNotNull(rezultat);
            Assert.AreEqual("Index", rezultat.ActionName);
            Assert.AreEqual("Home", rezultat.ControllerName);
        }

        // Tehnika: path, branch; MCDC i condition za uslov (A || B)
        // Slučaj: P2 (1-2-3-22), A = netačno, B = user.Uloga != Tutor je tačno
        [TestMethod]
        public async Task Dashboard_P2_KorisnikNijeTutor_PreusmjeravaNaPocetnu()
        {
            using var baza = new ApplicationDbContext(NapraviBazu());

            var rezultat = await NapraviController(NapraviStudenta(), baza).Dashboard() as RedirectToActionResult;

            Assert.IsNotNull(rezultat);
            Assert.AreEqual("Index", rezultat.ActionName);
            Assert.AreEqual("Home", rezultat.ControllerName);
        }

        // Tehnika: path, statement, branch
        // Slučaj: P3 (1-2-4-5-22), tutor nije verifikovan; bool? ima dvije vrijednosti različite od true
        [TestMethod]
        [DataRow(false)]
        [DataRow(null)]
        public async Task Dashboard_P3_TutorNijeVerifikovan_VracaPogledZaCekanje(bool? verifikovan)
        {
            using var baza = new ApplicationDbContext(NapraviBazu());

            var rezultat = await NapraviController(NapraviTutora(verifikovan), baza).Dashboard() as ViewResult;

            Assert.IsNotNull(rezultat);
            Assert.AreEqual("VerifikacijaNaCekanju", rezultat.ViewName);
        }

        // Tehnika: path, loop (0 prolaza); MCDC i condition za (A || B): A = netačno, B = netačno
        // Slučaj: P4 (1-2-4-6-7-18-19-20-21-22), verifikovan tutor bez termina
        [TestMethod]
        public async Task Dashboard_P4_BezTermina_VracaPraznuListu()
        {
            var (model, _) = await IzvrsiDoKraja(NapraviTutora());

            Assert.AreEqual("Amar", model.Ime);
            Assert.IsEmpty(model.NadolazaciTermini);
        }

        // Tehnika: path, statement, branch, loop (1 prolaz)
        // Slučaj: P5 (...7-8-9-11-12-14-15-17-7...), termin ima i predmet i studenta
        [TestMethod]
        public async Task Dashboard_P5_TerminSaPredmetomIStudentom_PopunjavaObaNaziva()
        {
            var (model, _) = await IzvrsiDoKraja(NapraviTutora(),
                NapraviPredmet(), NapraviStudenta(), NapraviTermin(idPredmeta: 1, idStudenta: "s1"));

            Assert.HasCount(1, model.NadolazaciTermini);
            Assert.AreEqual("Matematika", model.NadolazaciTermini[0].ImePredmeta);
            Assert.AreEqual("Lejla Begić", model.NadolazaciTermini[0].ImeStudenta);
        }

        // Tehnika: path, branch
        // Slučaj: P6 (...7-8-10-11-12-14-15-17-7...), termin nema predmet, ima studenta
        [TestMethod]
        public async Task Dashboard_P6_TerminBezPredmeta_ImePredmetaJeNull()
        {
            var (model, _) = await IzvrsiDoKraja(NapraviTutora(),
                NapraviStudenta(), NapraviTermin(idStudenta: "s1"));

            Assert.HasCount(1, model.NadolazaciTermini);
            Assert.IsNull(model.NadolazaciTermini[0].ImePredmeta);
            Assert.AreEqual("Lejla Begić", model.NadolazaciTermini[0].ImeStudenta);
        }

        // Tehnika: path, branch
        // Slučaj: P7 (...7-8-9-11-13-14-16-17-7...), slobodan termin: ima predmet, nema studenta
        [TestMethod]
        public async Task Dashboard_P7_TerminBezStudenta_ImeStudentaJeNull()
        {
            var (model, _) = await IzvrsiDoKraja(NapraviTutora(),
                NapraviPredmet(), NapraviTermin(idPredmeta: 1));

            Assert.HasCount(1, model.NadolazaciTermini);
            Assert.AreEqual("Matematika", model.NadolazaciTermini[0].ImePredmeta);
            Assert.IsNull(model.NadolazaciTermini[0].ImeStudenta);
        }

        // Tehnika: path
        // Slučaj: P8 (...7-8-9-11-12-14-16-17-7...), id studenta je upisan, ali student ne postoji u bazi
        [TestMethod]
        public async Task Dashboard_P8_StudentObrisanIzBaze_ImeStudentaJeNull()
        {
            var (model, _) = await IzvrsiDoKraja(NapraviTutora(),
                NapraviPredmet(), NapraviTermin(idPredmeta: 1, idStudenta: "obrisan"));

            Assert.HasCount(1, model.NadolazaciTermini);
            Assert.AreEqual("Matematika", model.NadolazaciTermini[0].ImePredmeta);
            Assert.IsNull(model.NadolazaciTermini[0].ImeStudenta);
        }

        // =====================================================================
        // MCDC - uslovi unutar LINQ upita (nisu čvorovi grafa, ali jesu odluke u kodu)
        // =====================================================================

        // Tehnika: MCDC, condition
        // Slučaj: filter termina (A: moj termin) && (B: u budućnosti); TT prolazi, FT i TF ne prolaze
        [TestMethod]
        [DataRow("t1", 1, 1, DisplayName = "A=T, B=T -> prikazan")]
        [DataRow("drugi", 1, 0, DisplayName = "A=F, B=T -> nije prikazan")]
        [DataRow("t1", -1, 0, DisplayName = "A=T, B=F -> nije prikazan")]
        public async Task Dashboard_Mcdc_FilterTermina(string idTutora, int dana, int ocekivano)
        {
            var (model, _) = await IzvrsiDoKraja(NapraviTutora(), NapraviTermin(dana, idTutora: idTutora));

            Assert.HasCount(ocekivano, model.NadolazaciTermini);
        }

        // Tehnika: MCDC, condition
        // Slučaj: filter transakcija sa 4 uslova (A: moja) && (B: uspješna) && (C: iznos > 0) && (D: ova godina);
        // N + 1 = 5 slučajeva: svi tačni, pa po jedan netačan
        [TestMethod]
        [DataRow("t1", StatusPlacanja.Uspjesno, 50.0, 0, 50.0, DisplayName = "TTTT -> ulazi u zaradu")]
        [DataRow("drugi", StatusPlacanja.Uspjesno, 50.0, 0, 0.0, DisplayName = "FTTT -> ne ulazi")]
        [DataRow("t1", StatusPlacanja.Vraceno, 50.0, 0, 0.0, DisplayName = "TFTT -> ne ulazi")]
        [DataRow("t1", StatusPlacanja.Uspjesno, -50.0, 0, 0.0, DisplayName = "TTFT -> ne ulazi")]
        [DataRow("t1", StatusPlacanja.Uspjesno, 50.0, -1, 0.0, DisplayName = "TTTF -> ne ulazi")]
        public async Task Dashboard_Mcdc_FilterTransakcija(
            string idTutora, StatusPlacanja status, double iznos, int pomakGodine, double ocekivanaZarada)
        {
            var datum = new DateTime(Sada.Year + pomakGodine, Sada.Month, 15);

            var (_, viewBag) = await IzvrsiDoKraja(NapraviTutora(), NapraviTransakciju(iznos, datum, idTutora, status));

            Assert.AreEqual(ocekivanaZarada, (double)viewBag.ZaradaOvaGodina);
        }

        // =====================================================================
        // LOOP COVERAGE - foreach nad terminima; zbog Take(10) najveći broj prolaza je n = 10
        // =====================================================================

        // Tehnika: loop
        // Slučaj: 0, 1, 2, m = 5, n - 1 = 9, n = 10 i n + 1 = 11 termina (jedanaesti se odbacuje)
        [TestMethod]
        [DataRow(0, 0)]
        [DataRow(1, 1)]
        [DataRow(2, 2)]
        [DataRow(5, 5)]
        [DataRow(9, 9)]
        [DataRow(10, 10)]
        [DataRow(11, 10)]
        public async Task Dashboard_Loop_BrojProlaza(int brojTermina, int ocekivanoProlaza)
        {
            // ubacuju se od najkasnijeg ka najranijem da bi se provjerio i redoslijed
            var termini = Enumerable.Range(1, brojTermina).Reverse().Select(d => (object)NapraviTermin(d)).ToArray();

            var (model, _) = await IzvrsiDoKraja(NapraviTutora(), termini);

            CollectionAssert.AreEqual(
                Enumerable.Range(1, ocekivanoProlaza).Select(d => Sada.AddDays(d)).ToList(),
                model.NadolazaciTermini.Select(t => t.Termin.datumIVrijeme).ToList());
        }

        // =====================================================================
        // DATA FLOW COVERAGE - parovi definicija -> upotreba (DU)
        // =====================================================================

        // Tehnika: data flow
        // Slučaj: transakcijeGodina -> zaradaPoMjesecima -> (JSON, zaradaOvajMjesec, zaradaOvaGodina)
        [TestMethod]
        public async Task Dashboard_DataFlow_ZaradaOdTransakcijaDoPrikaza()
        {
            var (_, viewBag) = await IzvrsiDoKraja(NapraviTutora(),
                NapraviTransakciju(10, new DateTime(Sada.Year, Sada.Month, 1)),
                NapraviTransakciju(20.5, new DateTime(Sada.Year, Sada.Month, 15)),
                NapraviTransakciju(100, new DateTime(Sada.Year, DrugiMjesec, 15)));

            var ocekivano = new double[12];
            ocekivano[Sada.Month - 1] = 30.5;
            ocekivano[DrugiMjesec - 1] = 100;

            CollectionAssert.AreEqual(ocekivano, JsonSerializer.Deserialize<double[]>((string)viewBag.ZaradaPoMjesecima));
            Assert.AreEqual(30.5, (double)viewBag.ZaradaOvajMjesec);
            Assert.AreEqual(130.5, (double)viewBag.ZaradaOvaGodina);
            Assert.AreEqual(Sada.Year, (int)viewBag.Godina);
        }

        // Tehnika: data flow
        // Slučaj: polja korisnika koja su definisana stižu nepromijenjena do modela i ViewBag-a
        [TestMethod]
        public async Task Dashboard_DataFlow_PodaciTutoraStizuDoModela()
        {
            var tutor = NapraviTutora();
            tutor.BrojOdrzanihCasova = 7;
            tutor.ProsjecnaOcjena = 4.5;
            tutor.CijenaPoSatu = 25;
            tutor.StanjeRacuna = 120;

            var (model, viewBag) = await IzvrsiDoKraja(tutor);

            Assert.AreEqual(7, model.BrojCasova);
            Assert.AreEqual(4.5, model.ProsjecnaOcjena);
            Assert.AreEqual(120.0, model.Balans);
            Assert.AreEqual(25.0, (double)viewBag.CijenaPoSatu);
            Assert.AreEqual(4.5, (double)viewBag.ProsjecnaOcjena);
        }

        // Tehnika: data flow
        // Slučaj: polja korisnika nisu definisana (null), pa se koristi vrijednost iza operatora ??
        [TestMethod]
        public async Task Dashboard_DataFlow_NedefinisanaPoljaPostajuNula()
        {
            var (model, viewBag) = await IzvrsiDoKraja(NapraviTutora());

            Assert.AreEqual(0, model.BrojCasova);
            Assert.AreEqual(0.0, model.ProsjecnaOcjena);
            Assert.AreEqual(0.0, (double)viewBag.CijenaPoSatu);
            Assert.AreEqual(0.0, (double)viewBag.ProsjecnaOcjena);
        }
    }
}
