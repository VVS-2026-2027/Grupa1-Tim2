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
using System.Security.Claims;

namespace Earn_Learn.Tests
{
    /// <summary>
    /// White box testovi za StudentController.OdaberiTermin(string tutorId).
    ///
    /// Oznake u kodu metode (radi lakšeg praćenja testova):
    ///   Uslov A: student == null
    ///   Uslov B: student.Uloga != Uloga.Student
    ///   Uslov C: student.Uloga != Uloga.Tutor
    ///   Odluka 1: A || (B &amp;&amp; C)            -> return View("PristupOdbijen")
    ///   Uslov D: tutor == null
    ///   Uslov E: tutor.Uloga != Uloga.Tutor
    ///   Odluka 2: D || E                       -> return NotFound()
    ///   Lambda L1/L2/L3: idTutora == tutorId, status == Slobodan, datumIVrijeme >= Now
    ///   Petlja: foreach (var t in termini)
    ///   Odluka 3: t.idPredmeta.HasValue
    ///   Odluka 4: p?.naziv ?? "—"
    /// </summary>
    [TestClass]
    public class StudentControllerOdaberiTerminTests
    {
        private const string IdTutora = "tutor1";
        private const string Crtica = "\u2014"; // zamjenska vrijednost kada naziv predmeta nije poznat

        // ---------- Pomoćne metode ----------

        private static Mock<UserManager<Korisnik>> UserManagerSaKorisnikom(Korisnik? korisnik)
        {
            var store = new Mock<IUserStore<Korisnik>>();
            var userManager = new Mock<UserManager<Korisnik>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
            userManager.Setup(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(korisnik);
            return userManager;
        }

        private static ApplicationDbContext NapraviBazu()
        {
            var opcije = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(opcije);
        }

        private static Korisnik NapraviKorisnika(string id, Uloga uloga)
        {
            return new Korisnik
            {
                Id = id,
                UserName = id,
                Ime = id,
                Prezime = "Test",
                Uloga = uloga
            };
        }

        private static void DodajValjanogTutora(ApplicationDbContext baza)
        {
            baza.Users.Add(NapraviKorisnika(IdTutora, Uloga.Tutor));
            baza.SaveChanges();
        }

        private static Termin NapraviTermin(int id, string idTutora = IdTutora,
            StatusTermina status = StatusTermina.Slobodan, int danaOdSada = 2, int? idPredmeta = null)
        {
            return new Termin
            {
                id = id,
                idTutora = idTutora,
                status = status,
                datumIVrijeme = DateTime.Now.AddDays(danaOdSada),
                idPredmeta = idPredmeta
            };
        }

        private static StudentController NapraviController(Korisnik? korisnik, ApplicationDbContext baza)
        {
            var httpContext = new DefaultHttpContext();
            return new StudentController(UserManagerSaKorisnikom(korisnik).Object, baza)
            {
                ControllerContext = new ControllerContext { HttpContext = httpContext },
                TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>())
            };
        }

        private static Dictionary<int, string> UzmiRjecnik(StudentController controller)
        {
            return (Dictionary<int, string>)controller.ViewData["TerminPredmeti"]!;
        }

        // =====================================================================
        // ODLUKA 1:  student == null || (student.Uloga != Student && student.Uloga != Tutor)
        // Tehnika MC/DC - za 3 uslova potrebna su n + 1 = 4 testa:
        //   T1: A=T            -> odluka TRUE  (par s T2 pokazuje nezavisan uticaj A)
        //   T2: A=F, B=F, C=T  -> odluka FALSE (par s T3 pokazuje nezavisan uticaj B)
        //   T3: A=F, B=T, C=T  -> odluka TRUE  (par s T4 pokazuje nezavisan uticaj C)
        //   T4: A=F, B=T, C=F  -> odluka FALSE
        // =====================================================================

        // White box metoda: MC/DC (uslov A) + pokrivenost grana + osnovna putanja BP2.
        // Slučaj: anonimni korisnik (GetUserAsync vraća null) -> A = true, B i C se ne evaluiraju (kratki spoj).
        [TestMethod]
        public async Task OdaberiTermin_AnonimniKorisnik_VracaPristupOdbijen()
        {
            using var baza = NapraviBazu();
            var controller = NapraviController(null, baza);

            var result = await controller.OdaberiTermin(IdTutora) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("PristupOdbijen", result.ViewName);
        }

        // White box metoda: MC/DC (uslov B) + pokrivenost naredbi + osnovna putanja BP1 (petlja 0 puta).
        // Slučaj: korisnik s ulogom Student -> A = false, B = false (C se ne evaluira); odluka FALSE,
        // tutor je valjan i nema termina, pa se petlja ne izvršava nijednom.
        [TestMethod]
        public async Task OdaberiTermin_StudentValjanTutorBezTermina_VracaPrazanPrikaz()
        {
            using var baza = NapraviBazu();
            DodajValjanogTutora(baza);
            var student = NapraviKorisnika("student1", Uloga.Student);
            var controller = NapraviController(student, baza);

            var result = await controller.OdaberiTermin(IdTutora) as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsNull(result.ViewName);
            Assert.IsEmpty((List<Termin>)result.Model!);
            Assert.IsEmpty(UzmiRjecnik(controller));
            Assert.AreEqual(IdTutora, ((Korisnik)controller.ViewData["Tutor"]!).Id);
        }

        // White box metoda: MC/DC (uslov B i C, par T2/T3) + pokrivenost grana + osnovna putanja BP4.
        // Slučaj: uloga SystemManager -> A = false, B = true, C = true; odluka TRUE.
        [TestMethod]
        public async Task OdaberiTermin_SystemManager_VracaPristupOdbijen()
        {
            using var baza = NapraviBazu();
            DodajValjanogTutora(baza);
            var admin = NapraviKorisnika("admin1", Uloga.SystemManager);
            var controller = NapraviController(admin, baza);

            var result = await controller.OdaberiTermin(IdTutora) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("PristupOdbijen", result.ViewName);
        }

        // White box metoda: MC/DC (uslov C, par T3/T4) + pokrivenost uslova + osnovna putanja BP3.
        // Slučaj: korisnik s ulogom Tutor (tutor smije birati termine kao student)
        // -> A = false, B = true, C = false; odluka FALSE, izvršavanje se nastavlja.
        [TestMethod]
        public async Task OdaberiTermin_TutorKaoKorisnik_NastavljaIzvrsavanje()
        {
            using var baza = NapraviBazu();
            DodajValjanogTutora(baza);
            var drugiTutor = NapraviKorisnika("tutor2", Uloga.Tutor);
            var controller = NapraviController(drugiTutor, baza);

            var result = await controller.OdaberiTermin(IdTutora) as ViewResult;

            Assert.IsNotNull(result);
            Assert.IsNull(result.ViewName);
        }

        // =====================================================================
        // ODLUKA 2:  tutor == null || tutor.Uloga != Uloga.Tutor
        // MC/DC za 2 uslova: 3 testa (D=T; D=F,E=T; D=F,E=F). Treći slučaj je test T2 iznad.
        // =====================================================================

        // White box metoda: MC/DC (uslov D) + pokrivenost grana + osnovna putanja BP5.
        // Slučaj: tutorId ne postoji u bazi -> D = true, E se ne evaluira.
        [TestMethod]
        public async Task OdaberiTermin_NepostojeciTutor_VracaNotFound()
        {
            using var baza = NapraviBazu();
            var student = NapraviKorisnika("student1", Uloga.Student);
            var controller = NapraviController(student, baza);

            var result = await controller.OdaberiTermin("nepostojeci") as NotFoundResult;

            Assert.IsNotNull(result);
        }

        // White box metoda: MC/DC (uslov E) + pokrivenost uslova + osnovna putanja BP6.
        // Slučaj: korisnik s tim id-em postoji, ali nije tutor -> D = false, E = true.
        [TestMethod]
        public async Task OdaberiTermin_IdKorisnikaKojiNijeTutor_VracaNotFound()
        {
            using var baza = NapraviBazu();
            baza.Users.Add(NapraviKorisnika("student2", Uloga.Student));
            baza.SaveChanges();
            var student = NapraviKorisnika("student1", Uloga.Student);
            var controller = NapraviController(student, baza);

            var result = await controller.OdaberiTermin("student2") as NotFoundResult;

            Assert.IsNotNull(result);
        }

        // =====================================================================
        // LINQ filter:  idTutora == tutorId && status == Slobodan && datumIVrijeme >= Now
        // =====================================================================

        // White box metoda: MC/DC nad uslovima lambde (L1, L2, L3) + pokrivenost uslova.
        // Slučaj: baza ima 4 termina; prvi zadovoljava sve uslove, a svaki od ostalih krši tačno jedan
        // uslov (drugi tutor, status Rezervisan, datum u prošlosti). Samo prvi smije ući u rezultat.
        [TestMethod]
        public async Task OdaberiTermin_FilterTermina_VracaSamoSlobodneBuduceTermineTutora()
        {
            using var baza = NapraviBazu();
            DodajValjanogTutora(baza);
            baza.Termin.Add(NapraviTermin(1));                                         // sve istinito
            baza.Termin.Add(NapraviTermin(2, idTutora: "tutor2"));                     // L1 = false
            baza.Termin.Add(NapraviTermin(3, status: StatusTermina.Rezervisan));       // L2 = false
            baza.Termin.Add(NapraviTermin(4, danaOdSada: -1));                         // L3 = false
            baza.SaveChanges();
            var controller = NapraviController(NapraviKorisnika("student1", Uloga.Student), baza);

            var result = await controller.OdaberiTermin(IdTutora) as ViewResult;

            Assert.IsNotNull(result);
            var model = (List<Termin>)result.Model!;
            Assert.HasCount(1, model);
            Assert.AreEqual(1, model[0].id);
        }

        // White box metoda: pokrivenost naredbi (naredba OrderBy).
        // Slučaj: termini su dodani redoslijedom koji nije hronološki; rezultat mora biti sortiran rastuće po datumu.
        [TestMethod]
        public async Task OdaberiTermin_ViseTermina_SortiranoPoDatumuRastuce()
        {
            using var baza = NapraviBazu();
            DodajValjanogTutora(baza);
            baza.Termin.Add(NapraviTermin(10, danaOdSada: 5));
            baza.Termin.Add(NapraviTermin(11, danaOdSada: 1));
            baza.Termin.Add(NapraviTermin(12, danaOdSada: 3));
            baza.SaveChanges();
            var controller = NapraviController(NapraviKorisnika("student1", Uloga.Student), baza);

            var result = await controller.OdaberiTermin(IdTutora) as ViewResult;

            Assert.IsNotNull(result);
            var ids = ((List<Termin>)result.Model!).Select(t => t.id).ToList();
            CollectionAssert.AreEqual(new List<int> { 11, 12, 10 }, ids);
        }

        // =====================================================================
        // PETLJA:  foreach (var t in termini)   (nema gornje granice broja iteracija, pa nema n+1 slučaja)
        // =====================================================================

        // White box metoda: testiranje petlji (jednostavna petlja) + osnovne putanje BP1 i BP8.
        // Slučajevi: 0 iteracija (petlja se preskače), 1 iteracija (minimum), 2 iteracije (ponavljanje),
        // 5 iteracija (tipičan broj). Svaki termin ima validan predmet, pa rječnik mora imati n unosa.
        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(5)]
        public async Task OdaberiTermin_PetljaSaNTermina_RjecnikImaNUnosa(int brojTermina)
        {
            using var baza = NapraviBazu();
            DodajValjanogTutora(baza);
            baza.Predmet.Add(new Predmet { id = 1, naziv = "Matematika" });
            for (int i = 1; i <= brojTermina; i++)
                baza.Termin.Add(NapraviTermin(i, idPredmeta: 1));
            baza.SaveChanges();
            var controller = NapraviController(NapraviKorisnika("student1", Uloga.Student), baza);

            var result = await controller.OdaberiTermin(IdTutora) as ViewResult;

            Assert.IsNotNull(result);
            Assert.HasCount(brojTermina, (List<Termin>)result.Model!);
            Assert.HasCount(brojTermina, UzmiRjecnik(controller));
        }

        // =====================================================================
        // UNUTAR PETLJE:  Odluka 3 (t.idPredmeta.HasValue) i Odluka 4 (p?.naziv ?? "—")
        // Napomena: p.naziv je obavezno polje (non-nullable), pa je lijevi operand ?? jednak null
        // samo kada je p == null. Slučaj "predmet postoji, a naziv je null" nije izvodljiv.
        // =====================================================================

        // White box metoda: pokrivenost grana (Odluka 3 = false) + osnovna putanja BP7.
        // Slučaj: termin nema predmet (idPredmeta == null) -> ne ulazi u rječnik.
        [TestMethod]
        public async Task OdaberiTermin_TerminBezPredmeta_NijeURjecniku()
        {
            using var baza = NapraviBazu();
            DodajValjanogTutora(baza);
            baza.Termin.Add(NapraviTermin(1, idPredmeta: null));
            baza.SaveChanges();
            var controller = NapraviController(NapraviKorisnika("student1", Uloga.Student), baza);

            var result = await controller.OdaberiTermin(IdTutora) as ViewResult;

            Assert.IsNotNull(result);
            Assert.HasCount(1, (List<Termin>)result.Model!);
            Assert.IsFalse(UzmiRjecnik(controller).ContainsKey(1));
        }

        // White box metoda: pokrivenost grana (Odluka 3 = true, Odluka 4: p != null) + osnovna putanja BP8.
        // Slučaj: termin ima predmet koji postoji -> u rječniku je njegov naziv.
        [TestMethod]
        public async Task OdaberiTermin_TerminSaPostojecimPredmetom_RjecnikSadrziNaziv()
        {
            using var baza = NapraviBazu();
            DodajValjanogTutora(baza);
            baza.Predmet.Add(new Predmet { id = 1, naziv = "Matematika" });
            baza.Termin.Add(NapraviTermin(1, idPredmeta: 1));
            baza.SaveChanges();
            var controller = NapraviController(NapraviKorisnika("student1", Uloga.Student), baza);

            await controller.OdaberiTermin(IdTutora);

            Assert.AreEqual("Matematika", UzmiRjecnik(controller)[1]);
        }

        // White box metoda: pokrivenost grana (Odluka 4: p == null, desni operand ??) + osnovna putanja BP9.
        // Slučaj: idPredmeta pokazuje na predmet kojeg nema u bazi -> upisuje se zamjenska crtica.
        [TestMethod]
        public async Task OdaberiTermin_TerminSaNepostojecimPredmetom_RjecnikSadrziCrticu()
        {
            using var baza = NapraviBazu();
            DodajValjanogTutora(baza);
            baza.Termin.Add(NapraviTermin(1, idPredmeta: 999));
            baza.SaveChanges();
            var controller = NapraviController(NapraviKorisnika("student1", Uloga.Student), baza);

            await controller.OdaberiTermin(IdTutora);

            Assert.AreEqual(Crtica, UzmiRjecnik(controller)[1]);
        }

        // =====================================================================
        // TOK PODATAKA (data flow)
        // =====================================================================

        // White box metoda: testiranje toka podataka (all-defs / all-uses za varijablu terminPredmeti).
        // Definicija: new Dictionary + dodjela terminPredmeti[t.id] unutar petlje; upotreba: ViewBag.TerminPredmeti.
        // Slučaj: u jednoj petlji se izmijenjaju sve tri grane (predmet postoji / nema ga / nepostojeći predmet),
        // pa se provjerava da svaka definicija stiže do upotrebe i da neizvršene grane ne ostavljaju tragove.
        [TestMethod]
        public async Task OdaberiTermin_MjesaniTermini_RjecnikOdgovaraSvakojGrani()
        {
            using var baza = NapraviBazu();
            DodajValjanogTutora(baza);
            baza.Predmet.Add(new Predmet { id = 1, naziv = "Matematika" });
            baza.Termin.Add(NapraviTermin(1, danaOdSada: 1, idPredmeta: 1));       // predmet postoji
            baza.Termin.Add(NapraviTermin(2, danaOdSada: 2, idPredmeta: null));    // bez predmeta
            baza.Termin.Add(NapraviTermin(3, danaOdSada: 3, idPredmeta: 999));     // predmet ne postoji
            baza.SaveChanges();
            var controller = NapraviController(NapraviKorisnika("student1", Uloga.Student), baza);

            var result = await controller.OdaberiTermin(IdTutora) as ViewResult;

            Assert.IsNotNull(result);
            var rjecnik = UzmiRjecnik(controller);
            Assert.HasCount(3, (List<Termin>)result.Model!);
            Assert.HasCount(2, rjecnik);
            Assert.AreEqual("Matematika", rjecnik[1]);
            Assert.IsFalse(rjecnik.ContainsKey(2));
            Assert.AreEqual(Crtica, rjecnik[3]);
        }
    }
}