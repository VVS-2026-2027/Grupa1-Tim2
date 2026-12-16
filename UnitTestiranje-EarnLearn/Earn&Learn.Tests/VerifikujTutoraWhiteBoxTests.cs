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
    /// White-box testovi za SystemManagerController.VerifikujTutora(string).
    /// Brojevi čvorova (npr. "čvor 8") odnose se na kontrolni graf iz RasimCesko.md:
    ///  1: tutor == null | 2: Uloga != Tutor | 3: return NotFound | 4: ??= | 5: dodjela "[]"
    ///  6: !IsNullOrEmpty | 7: != "[]" | 8: ids != null | 9: foreach | 10: !postoji
    ///  11: Add + dodano++ | 12: preskoceno++ | 13: JSON = "[]" | 14: HasValue
    ///  15: !vecPostoji | 16: Add + dodano++ | 17: preskoceno++ | 18: PredmetNaCekanjaId = null
    ///  19: ukupno > 0 | 20: procenat + dodavanje u poruku | 21: TempData | 22: return
    /// </summary>
    [TestClass]
    public class VerifikujTutoraWhiteBoxTests
    {
        private const string OsnovnaPoruka = "Tutor Amar Hodžić je uspješno verifikovan.";

        // ---------- Pomoćne metode ----------

        private static Mock<UserManager<Korisnik>> NapraviUserManagerKojiNalaziKorisnika(string id, Korisnik? korisnik)
        {
            var store = new Mock<IUserStore<Korisnik>>();
            var userManager = new Mock<UserManager<Korisnik>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
            userManager.Setup(m => m.FindByIdAsync(id)).ReturnsAsync(korisnik);
            userManager.Setup(m => m.UpdateAsync(It.IsAny<Korisnik>())).ReturnsAsync(IdentityResult.Success);
            return userManager;
        }

        private static SystemManagerController NapraviController(
            Mock<UserManager<Korisnik>> userManager, ApplicationDbContext baza)
        {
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

        private static void Ubaci(DbContextOptions<ApplicationDbContext> opcije, params object[] entiteti)
        {
            using var baza = new ApplicationDbContext(opcije);
            baza.AddRange(entiteti);
            baza.SaveChanges();
        }

        private static Korisnik NapraviKorisnika(string id, Uloga uloga, string? json = "[]", int? predmetNaCekanjaId = null)
        {
            return new Korisnik
            {
                Id = id,
                UserName = id,
                Ime = "Amar",
                Prezime = "Hodžić",
                Email = id + "@test.ba",
                Uloga = uloga,
                PredmetiNaCekanjuJson = json!,
                PredmetNaCekanjaId = predmetNaCekanjaId
            };
        }

        private static KorisnikPredmet Veza(string idKorisnika, int idPredmeta) =>
            new KorisnikPredmet { idKorisnika = idKorisnika, idPredmeta = idPredmeta };

        // =====================================================================
        // PATH COVERAGE (bazni skup od 12 linearno nezavisnih putanja, V(G) = 12)
        // Ujedno pokrivaju Statement i Branch coverage (vidi izvještaj, tabela 2.1)
        // =====================================================================

        // White-box: Path / Branch / MCDC (uslov 1 = true, čvor 1) — P1: 1-3-22
        // Slučaj: korisnik s datim id-em ne postoji (tutor == null) -> NotFound.
        [TestMethod]
        public async Task VerifikujTutora_P1_TutorNePostoji_VracaNotFound()
        {
            using var baza = new ApplicationDbContext(NapraviOpcije());
            var userManager = NapraviUserManagerKojiNalaziKorisnika("x", null);
            var controller = NapraviController(userManager, baza);

            var result = await controller.VerifikujTutora("x");

            Assert.IsInstanceOfType<NotFoundResult>(result);
            userManager.Verify(m => m.UpdateAsync(It.IsAny<Korisnik>()), Times.Never);
        }

        // White-box: Path / Branch / MCDC (uslov 1 = false, uslov 2 = true, čvorovi 1,2) — P2: 1-2-3-22
        // Slučaj: korisnik postoji, ali nije tutor (Student) -> NotFound, bez izmjena.
        [TestMethod]
        public async Task VerifikujTutora_P2_KorisnikNijeTutor_VracaNotFound()
        {
            using var baza = new ApplicationDbContext(NapraviOpcije());
            var student = NapraviKorisnika("s1", Uloga.Student);
            var userManager = NapraviUserManagerKojiNalaziKorisnika("s1", student);
            var controller = NapraviController(userManager, baza);

            var result = await controller.VerifikujTutora("s1");

            Assert.IsInstanceOfType<NotFoundResult>(result);
            Assert.IsNull(student.VerifikovanTutor);
            userManager.Verify(m => m.UpdateAsync(It.IsAny<Korisnik>()), Times.Never);
        }

        // White-box: Path / Condition / MCDC (A = true, B = false za uslov !IsNullOrEmpty && != "[]") — P3: 1-2-4-6-7-14-19-21-22
        // Slučaj: JSON je "[]" i nema pojedinačnog predmeta -> verifikacija bez dodavanja, poruka bez statistike.
        [TestMethod]
        public async Task VerifikujTutora_P3_JsonPrazanNiz_VerifikujeBezDodavanja()
        {
            var opcije = NapraviOpcije();
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, "[]");
            var userManager = NapraviUserManagerKojiNalaziKorisnika("t1", tutor);
            var controller = NapraviController(userManager, baza);

            var result = await controller.VerifikujTutora("t1") as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("ZahtjeviZaVerifikaciju", result.ActionName);
            Assert.AreEqual(true, tutor.VerifikovanTutor);
            Assert.AreEqual(OsnovnaPoruka, controller.TempData["Uspjeh"]);
            userManager.Verify(m => m.UpdateAsync(tutor), Times.Once);
            using var provjera = new ApplicationDbContext(opcije);
            Assert.AreEqual(0, provjera.KorisnikPredmet.Count());
        }

        // White-box: Path / Branch (čvor 4 = true, operator ??=) — P4: 1-2-4-5-6-7-14-19-21-22
        // Slučaj: JSON je null -> ??= ga postavlja na "[]", pa se petlja ne izvršava.
        [TestMethod]
        public async Task VerifikujTutora_P4_JsonNull_PostavljaSeNaPrazanNiz()
        {
            var opcije = NapraviOpcije();
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, null);
            var controller = NapraviController(NapraviUserManagerKojiNalaziKorisnika("t1", tutor), baza);

            var result = await controller.VerifikujTutora("t1") as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(true, tutor.VerifikovanTutor);
            Assert.AreEqual("[]", tutor.PredmetiNaCekanjuJson);
            Assert.AreEqual(OsnovnaPoruka, controller.TempData["Uspjeh"]);
            using var provjera = new ApplicationDbContext(opcije);
            Assert.AreEqual(0, provjera.KorisnikPredmet.Count());
        }

        // White-box: Path / Condition / MCDC (A = false za !IsNullOrEmpty, čvor 6 = false) — P5: 1-2-4-6-14-19-21-22
        // Slučaj: JSON je prazan string -> blok s deserijalizacijom se preskače, JSON ostaje nepromijenjen.
        [TestMethod]
        public async Task VerifikujTutora_P5_JsonPrazanString_PreskacePetljuINeMijenjaJson()
        {
            var opcije = NapraviOpcije();
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, "");
            var controller = NapraviController(NapraviUserManagerKojiNalaziKorisnika("t1", tutor), baza);

            var result = await controller.VerifikujTutora("t1") as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(true, tutor.VerifikovanTutor);
            Assert.AreEqual("", tutor.PredmetiNaCekanjuJson);
            Assert.AreEqual(OsnovnaPoruka, controller.TempData["Uspjeh"]);
            using var provjera = new ApplicationDbContext(opcije);
            Assert.AreEqual(0, provjera.KorisnikPredmet.Count());
        }

        // White-box: Path / Branch (čvor 8 = false, ids == null) — P6: 1-2-4-6-7-8-13-14-19-21-22
        // Slučaj: JSON je tekst "null" -> Deserialize vraća null, petlja se ne ulazi, JSON se resetuje na "[]".
        [TestMethod]
        public async Task VerifikujTutora_P6_JsonTekstNull_IdsJeNullIResetujeJson()
        {
            var opcije = NapraviOpcije();
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, "null");
            var controller = NapraviController(NapraviUserManagerKojiNalaziKorisnika("t1", tutor), baza);

            var result = await controller.VerifikujTutora("t1") as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("[]", tutor.PredmetiNaCekanjuJson);
            Assert.AreEqual(OsnovnaPoruka, controller.TempData["Uspjeh"]);
            using var provjera = new ApplicationDbContext(opcije);
            Assert.AreEqual(0, provjera.KorisnikPredmet.Count());
        }

        // White-box: Path / Loop coverage (0 iteracija, čvor 9 = false) — P7: 1-2-4-6-7-8-9-13-14-19-21-22
        // Slučaj: JSON je "[ ]" (prazna lista, ali različit od "[]") -> petlja se izvršava nula puta.
        [TestMethod]
        public async Task VerifikujTutora_P7_JsonPraznaListaSaRazmakom_PetljaNulaIteracija()
        {
            var opcije = NapraviOpcije();
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, "[ ]");
            var controller = NapraviController(NapraviUserManagerKojiNalaziKorisnika("t1", tutor), baza);

            var result = await controller.VerifikujTutora("t1") as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("[]", tutor.PredmetiNaCekanjuJson);
            Assert.AreEqual(OsnovnaPoruka, controller.TempData["Uspjeh"]);
            using var provjera = new ApplicationDbContext(opcije);
            Assert.AreEqual(0, provjera.KorisnikPredmet.Count());
        }

        // White-box: Path / Loop coverage (tačno 1 iteracija) / Branch (čvor 10 = true) / Statement (čvorovi 11, 20)
        // P8: 1-2-4-6-7-8-9-10-11-9-13-14-19-20-21-22
        // Slučaj: lista sadrži jedan predmet koji tutor još nema -> dodaje se, poruka "1 od 1 (100%)".
        [TestMethod]
        public async Task VerifikujTutora_P8_JedanNoviPredmetUListi_DodajeGa()
        {
            var opcije = NapraviOpcije();
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, "[1]");
            var controller = NapraviController(NapraviUserManagerKojiNalaziKorisnika("t1", tutor), baza);

            var result = await controller.VerifikujTutora("t1") as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("[]", tutor.PredmetiNaCekanjuJson);
            Assert.AreEqual(OsnovnaPoruka + " Dodano predmeta: 1 od 1 (100%).", controller.TempData["Uspjeh"]);
            using var provjera = new ApplicationDbContext(opcije);
            Assert.AreEqual(1, provjera.KorisnikPredmet.Count(kp => kp.idKorisnika == "t1" && kp.idPredmeta == 1));
        }

        // White-box: Path / Branch (čvor 10 = false) / Statement (čvor 12) — P9: 1-2-4-6-7-8-9-10-12-9-13-14-19-20-21-22
        // Slučaj: predmet iz liste tutor već ima -> preskače se, bez duplikata, poruka "0 od 1 (0%)".
        [TestMethod]
        public async Task VerifikujTutora_P9_JedanPostojeciPredmetUListi_PreskacaGa()
        {
            var opcije = NapraviOpcije();
            Ubaci(opcije, Veza("t1", 1));
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, "[1]");
            var controller = NapraviController(NapraviUserManagerKojiNalaziKorisnika("t1", tutor), baza);

            var result = await controller.VerifikujTutora("t1") as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(OsnovnaPoruka + " Dodano predmeta: 0 od 1 (0%).", controller.TempData["Uspjeh"]);
            using var provjera = new ApplicationDbContext(opcije);
            Assert.AreEqual(1, provjera.KorisnikPredmet.Count());
        }

        // White-box: Path / Branch (čvorovi 14 = true, 15 = true) / Statement (čvor 16, 18) — P10: 1-2-4-6-7-14-15-16-18-19-20-21-22
        // Slučaj: nema liste, ali postoji pojedinačni predmet na čekanju koji tutor nema -> dodaje se i briše oznaka.
        [TestMethod]
        public async Task VerifikujTutora_P10_NoviPojedinacniPredmet_DodajeGaIBriseOznaku()
        {
            var opcije = NapraviOpcije();
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, "[]", 5);
            var controller = NapraviController(NapraviUserManagerKojiNalaziKorisnika("t1", tutor), baza);

            var result = await controller.VerifikujTutora("t1") as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.IsNull(tutor.PredmetNaCekanjaId);
            Assert.AreEqual(OsnovnaPoruka + " Dodano predmeta: 1 od 1 (100%).", controller.TempData["Uspjeh"]);
            using var provjera = new ApplicationDbContext(opcije);
            Assert.AreEqual(5, provjera.KorisnikPredmet.Single().idPredmeta);
        }

        // White-box: Path / Branch (čvor 15 = false) / Statement (čvor 17) — P11: 1-2-4-6-7-14-15-17-18-19-20-21-22
        // Slučaj: pojedinačni predmet na čekanju tutor već ima -> preskače se, oznaka se briše, bez duplikata.
        [TestMethod]
        public async Task VerifikujTutora_P11_PostojeciPojedinacniPredmet_PreskacaGa()
        {
            var opcije = NapraviOpcije();
            Ubaci(opcije, Veza("t1", 5));
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, "[]", 5);
            var controller = NapraviController(NapraviUserManagerKojiNalaziKorisnika("t1", tutor), baza);

            var result = await controller.VerifikujTutora("t1") as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.IsNull(tutor.PredmetNaCekanjaId);
            Assert.AreEqual(OsnovnaPoruka + " Dodano predmeta: 0 od 1 (0%).", controller.TempData["Uspjeh"]);
            using var provjera = new ApplicationDbContext(opcije);
            Assert.AreEqual(1, provjera.KorisnikPredmet.Count());
        }

        // White-box: Path / Data flow (dodano se definiše u 11 i 16, koristi u 20) — P12: 1-2-4-6-7-8-9-10-11-9-13-14-15-16-18-19-20-21-22
        // Slučaj: novi predmet u listi + novi pojedinačni predmet -> oba se dodaju, poruka "2 od 2 (100%)".
        [TestMethod]
        public async Task VerifikujTutora_P12_NoviPredmetUListiINoviPojedinacni_DodajeOba()
        {
            var opcije = NapraviOpcije();
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, "[2]", 5);
            var userManager = NapraviUserManagerKojiNalaziKorisnika("t1", tutor);
            var controller = NapraviController(userManager, baza);

            var result = await controller.VerifikujTutora("t1") as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("[]", tutor.PredmetiNaCekanjuJson);
            Assert.IsNull(tutor.PredmetNaCekanjaId);
            Assert.AreEqual(OsnovnaPoruka + " Dodano predmeta: 2 od 2 (100%).", controller.TempData["Uspjeh"]);
            userManager.Verify(m => m.UpdateAsync(tutor), Times.Once);
            using var provjera = new ApplicationDbContext(opcije);
            Assert.AreEqual(2, provjera.KorisnikPredmet.Count());
        }

        // =====================================================================
        // LOOP COVERAGE (0 i 1 iteracija pokrivene u P7 i P8; ovdje više iteracija)
        // =====================================================================

        // White-box: Loop coverage (više iteracija, oba ishoda čvora 10 u istoj petlji) / Data flow (dodano, preskoceno -> procenat)
        // Slučaj: [1,2,3], tutor već ima predmet 1 -> 2 dodana, 1 preskočen, 2*100/3 = 66%.
        [TestMethod]
        public async Task VerifikujTutora_Loop_ViseIteracijaMijesano_DodajeNoveIPreskaceStare()
        {
            var opcije = NapraviOpcije();
            Ubaci(opcije, Veza("t1", 1));
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, "[1,2,3]");
            var controller = NapraviController(NapraviUserManagerKojiNalaziKorisnika("t1", tutor), baza);

            var result = await controller.VerifikujTutora("t1") as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(OsnovnaPoruka + " Dodano predmeta: 2 od 3 (66%).", controller.TempData["Uspjeh"]);
            using var provjera = new ApplicationDbContext(opcije);
            Assert.AreEqual(3, provjera.KorisnikPredmet.Count(kp => kp.idKorisnika == "t1"));
        }

        // =====================================================================
        // DATA FLOW COVERAGE (def-use parovi za dodano, preskoceno, ukupno, procenat, poruka)
        // =====================================================================

        // White-box: Data flow (def dodano=0 -> use u 20; def preskoceno++ u 12 -> use u ukupno; c-use procenat cjelobrojno dijeljenje)
        // Slučaj: 1 dodan, 2 preskočena -> 1*100/3 = 33% (cjelobrojno dijeljenje, odsijeca se decimalni dio).
        [TestMethod]
        public async Task VerifikujTutora_DataFlow_ProcenatSeCjelobrojnoZaokruzuje()
        {
            var opcije = NapraviOpcije();
            Ubaci(opcije, Veza("t1", 1), Veza("t1", 2));
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, "[1,2,3]");
            var controller = NapraviController(NapraviUserManagerKojiNalaziKorisnika("t1", tutor), baza);

            await controller.VerifikujTutora("t1");

            Assert.AreEqual(OsnovnaPoruka + " Dodano predmeta: 1 od 3 (33%).", controller.TempData["Uspjeh"]);
        }

        // =====================================================================
        // CONDITION / MCDC COVERAGE za složene uslove u lambda izrazima
        //   (kp.idKorisnika == tutor.Id && kp.idPredmeta == predmetId)
        //   (kp.idKorisnika == tutor.Id && kp.idPredmeta == tutor.PredmetNaCekanjaId.Value)
        // Za svaki uslov: (T,T)=true pokrivaju P9 / P11; ovdje (F,T)=false i (T,F)=false.
        // =====================================================================

        // White-box: MCDC (lambda u petlji, prvi operand = false, drugi = true)
        // Slučaj: isti predmet postoji, ali kod DRUGOG korisnika -> za ovog tutora se i dalje dodaje.
        [TestMethod]
        public async Task VerifikujTutora_MCDC_ListaPredmetPostojiKodDrugogKorisnika_DodajeSeZaTutora()
        {
            var opcije = NapraviOpcije();
            Ubaci(opcije, Veza("drugi", 1));
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, "[1]");
            var controller = NapraviController(NapraviUserManagerKojiNalaziKorisnika("t1", tutor), baza);

            await controller.VerifikujTutora("t1");

            Assert.AreEqual(OsnovnaPoruka + " Dodano predmeta: 1 od 1 (100%).", controller.TempData["Uspjeh"]);
            using var provjera = new ApplicationDbContext(opcije);
            Assert.AreEqual(1, provjera.KorisnikPredmet.Count(kp => kp.idKorisnika == "t1" && kp.idPredmeta == 1));
        }

        // White-box: MCDC (lambda u petlji, prvi operand = true, drugi = false)
        // Slučaj: isti tutor ima DRUGI predmet, a na čekanju je predmet 1 -> predmet 1 se dodaje.
        [TestMethod]
        public async Task VerifikujTutora_MCDC_ListaTutorImaDrugiPredmet_DodajeSeTrazeni()
        {
            var opcije = NapraviOpcije();
            Ubaci(opcije, Veza("t1", 2));
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, "[1]");
            var controller = NapraviController(NapraviUserManagerKojiNalaziKorisnika("t1", tutor), baza);

            await controller.VerifikujTutora("t1");

            Assert.AreEqual(OsnovnaPoruka + " Dodano predmeta: 1 od 1 (100%).", controller.TempData["Uspjeh"]);
            using var provjera = new ApplicationDbContext(opcije);
            Assert.AreEqual(2, provjera.KorisnikPredmet.Count(kp => kp.idKorisnika == "t1"));
        }

        // White-box: MCDC (lambda za pojedinačni predmet, prvi operand = false, drugi = true)
        // Slučaj: predmet na čekanju postoji kod DRUGOG korisnika -> za ovog tutora se dodaje.
        [TestMethod]
        public async Task VerifikujTutora_MCDC_PojedinacniPredmetPostojiKodDrugogKorisnika_DodajeSeZaTutora()
        {
            var opcije = NapraviOpcije();
            Ubaci(opcije, Veza("drugi", 5));
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, "[]", 5);
            var controller = NapraviController(NapraviUserManagerKojiNalaziKorisnika("t1", tutor), baza);

            await controller.VerifikujTutora("t1");

            Assert.AreEqual(OsnovnaPoruka + " Dodano predmeta: 1 od 1 (100%).", controller.TempData["Uspjeh"]);
            using var provjera = new ApplicationDbContext(opcije);
            Assert.AreEqual(1, provjera.KorisnikPredmet.Count(kp => kp.idKorisnika == "t1" && kp.idPredmeta == 5));
        }

        // White-box: MCDC (lambda za pojedinačni predmet, prvi operand = true, drugi = false)
        // Slučaj: tutor ima DRUGI predmet, a na čekanju je predmet 5 -> predmet 5 se dodaje.
        [TestMethod]
        public async Task VerifikujTutora_MCDC_PojedinacniTutorImaDrugiPredmet_DodajeSeTrazeni()
        {
            var opcije = NapraviOpcije();
            Ubaci(opcije, Veza("t1", 6));
            using var baza = new ApplicationDbContext(opcije);
            var tutor = NapraviKorisnika("t1", Uloga.Tutor, "[]", 5);
            var controller = NapraviController(NapraviUserManagerKojiNalaziKorisnika("t1", tutor), baza);

            await controller.VerifikujTutora("t1");

            Assert.AreEqual(OsnovnaPoruka + " Dodano predmeta: 1 od 1 (100%).", controller.TempData["Uspjeh"]);
            using var provjera = new ApplicationDbContext(opcije);
            Assert.AreEqual(2, provjera.KorisnikPredmet.Count(kp => kp.idKorisnika == "t1"));
        }
    }
}
