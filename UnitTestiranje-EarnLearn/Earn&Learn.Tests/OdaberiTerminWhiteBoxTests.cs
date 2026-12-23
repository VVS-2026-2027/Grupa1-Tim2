using Earn_Learn.Controllers;
using Earn_Learn.Data;
using Earn_Learn.Enums;
using Earn_Learn.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Security.Claims;

namespace Earn_Learn.Tests
{
    [TestClass]
    public class OdaberiTerminWhiteBoxTests
    {
        private static DbContextOptions<ApplicationDbContext> Opcije(params object[] entiteti)
        {
            var opcije = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            using var baza = new ApplicationDbContext(opcije);
            baza.AddRange(entiteti);
            baza.SaveChanges();
            return opcije;
        }

        private static Korisnik Osoba(string id, Uloga uloga) =>
            new() { Id = id, UserName = id, Ime = id, Prezime = id, Uloga = uloga };

        private static StudentController Kontroler(ApplicationDbContext baza, Uloga? uloga)
        {
            var store = new Mock<IUserStore<Korisnik>>();
            var um = new Mock<UserManager<Korisnik>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
            um.Setup(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
              .ReturnsAsync(uloga == null ? null : Osoba("prijavljen", uloga.Value));
            return new StudentController(um.Object, baza);
        }

        // Datum je uvijek više od 24 h u budućnosti i pada na traženi dan.
        private static DateTime Sljedeci(DayOfWeek dan)
        {
            var datum = DateTime.Today.AddDays(2);
            while (datum.DayOfWeek != dan) datum = datum.AddDays(1);
            return datum.AddHours(12);
        }

        private static double VikendFaktor(DateTime d) =>
            d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? 1.20 : 1.0;

        private static Termin NoviTermin(int id, DateTime datum,
            TipInstrukcija tip = TipInstrukcija.Uzivo, int? predmet = null) => new()
        {
            id = id, idTutora = "t1", status = StatusTermina.Slobodan,
            datumIVrijeme = datum, tipInstrukcija = tip, idPredmeta = predmet, cijena = 100
        };

        private static async Task<(List<Termin> Termini, Dictionary<int, string> Predmeti,
            Dictionary<int, double> Cijene)> Izvrsi(params object[] entiteti)
        {
            var opcije = Opcije(entiteti.Append(Osoba("t1", Uloga.Tutor)).ToArray());
            using var baza = new ApplicationDbContext(opcije);
            var controller = Kontroler(baza, Uloga.Student);
            var view = (ViewResult)await controller.OdaberiTermin("t1");
            return ((List<Termin>)view.Model!,
                    (Dictionary<int, string>)controller.ViewBag.TerminPredmeti,
                    (Dictionary<int, double>)controller.ViewBag.CijeneTermina);
        }

        // Statement coverage: izvršavaju se sve naredbe unutar petlje (predmet, online i last-minute popust)
        [TestMethod]
        public async Task Statement_SveNaredbePetlje_RacunaCijenu()
        {
            var datum = DateTime.Now.AddHours(2);
            var r = await Izvrsi(new Predmet { id = 1, naziv = "Matematika" },
                NoviTermin(1, datum, TipInstrukcija.Online, 1));
            Assert.AreEqual("Matematika", r.Predmeti[1]);
            Assert.AreEqual(Math.Round(100 * VikendFaktor(datum) * 0.90 * 0.85, 2), r.Cijene[1], 0.001);
        }

        // Statement coverage: naredba za vikend doplatu
        [TestMethod]
        public async Task Statement_Vikend_DodajeDoplatu()
        {
            var r = await Izvrsi(NoviTermin(1, Sljedeci(DayOfWeek.Saturday)));
            Assert.AreEqual(120, r.Cijene[1], 0.001);
        }

        // Branch coverage: odluka 1 = true
        [TestMethod]
        public async Task Branch_NijePrijavljen_PristupOdbijen()
        {
            using var baza = new ApplicationDbContext(Opcije());
            var result = await Kontroler(baza, null).OdaberiTermin("t1");
            Assert.AreEqual("PristupOdbijen", ((ViewResult)result).ViewName);
        }

        // Branch coverage: odluka 1 = false, odluka 2 = true
        [TestMethod]
        public async Task Branch_TutorNePostoji_NotFound()
        {
            using var baza = new ApplicationDbContext(Opcije());
            var result = await Kontroler(baza, Uloga.Student).OdaberiTermin("nema");
            Assert.IsInstanceOfType<NotFoundResult>(result);
        }

        // Branch coverage: sve odluke u petlji = false
        [TestMethod]
        public async Task Branch_BezPopustaIDoplate_OsnovnaCijena()
        {
            var r = await Izvrsi(NoviTermin(1, Sljedeci(DayOfWeek.Wednesday)));
            Assert.AreEqual(100, r.Cijene[1], 0.001);
            Assert.IsFalse(r.Predmeti.ContainsKey(1));
        }

        // Condition coverage: A=true (student == null)
        [TestMethod]
        public async Task Condition_StudentNull_PristupOdbijen()
        {
            using var baza = new ApplicationDbContext(Opcije());
            var result = await Kontroler(baza, null).OdaberiTermin("t1");
            Assert.AreEqual("PristupOdbijen", ((ViewResult)result).ViewName);
        }

        // Condition coverage: A=false, B=true, C=true (uloga SystemManager)
        [TestMethod]
        public async Task Condition_SystemManager_PristupOdbijen()
        {
            using var baza = new ApplicationDbContext(Opcije());
            var result = await Kontroler(baza, Uloga.SystemManager).OdaberiTermin("t1");
            Assert.AreEqual("PristupOdbijen", ((ViewResult)result).ViewName);
        }

        // Condition coverage: B=false (uloga Student) i D=true (tutor == null)
        [TestMethod]
        public async Task Condition_Student_TutorNull()
        {
            using var baza = new ApplicationDbContext(Opcije());
            var result = await Kontroler(baza, Uloga.Student).OdaberiTermin("nema");
            Assert.IsInstanceOfType<NotFoundResult>(result);
        }

        // Condition coverage: B=true, C=false (uloga Tutor) i D=true
        [TestMethod]
        public async Task Condition_Tutor_ProlaziProvjeru()
        {
            using var baza = new ApplicationDbContext(Opcije());
            var result = await Kontroler(baza, Uloga.Tutor).OdaberiTermin("nema");
            Assert.IsInstanceOfType<NotFoundResult>(result);
        }

        // Condition coverage: D=false, E=true (traženi korisnik nije tutor)
        [TestMethod]
        public async Task Condition_TrazeniNijeTutor_NotFound()
        {
            using var baza = new ApplicationDbContext(Opcije(Osoba("s2", Uloga.Student)));
            var result = await Kontroler(baza, Uloga.Student).OdaberiTermin("s2");
            Assert.IsInstanceOfType<NotFoundResult>(result);
        }

        // Condition coverage: uslovi u Where izrazu (drugi tutor, zauzet termin, prošli termin) te D=false, E=false
        [TestMethod]
        public async Task Condition_Where_VracaSamoSlobodneBuduce()
        {
            var buduci = Sljedeci(DayOfWeek.Wednesday);
            var tudji = NoviTermin(2, buduci);
            tudji.idTutora = "t2";
            var zauzet = NoviTermin(3, buduci);
            zauzet.status = StatusTermina.Rezervisan;
            var r = await Izvrsi(NoviTermin(1, buduci), tudji, zauzet,
                NoviTermin(4, DateTime.Now.AddDays(-1)));
            Assert.AreEqual(1, r.Termini.Count);
            Assert.AreEqual(1, r.Termini[0].id);
        }

        // Condition coverage: p?.naziv je null (predmet ne postoji)
        [TestMethod]
        public async Task Condition_PredmetNePostoji_Crtica()
        {
            var r = await Izvrsi(NoviTermin(1, Sljedeci(DayOfWeek.Wednesday), predmet: 99));
            Assert.AreEqual("—", r.Predmeti[1]);
        }

        // MC/DC: A || (B && C): parovi (A), (B), (C) nezavisno mijenjaju ishod
        [TestMethod]
        [DataRow(null, true)]
        [DataRow(Uloga.SystemManager, true)]
        [DataRow(Uloga.Student, false)]
        [DataRow(Uloga.Tutor, false)]
        public async Task Mcdc_ProvjeraPristupa(object? uloga, bool odbijen)
        {
            using var baza = new ApplicationDbContext(Opcije());
            var result = await Kontroler(baza, (Uloga?)uloga).OdaberiTermin("nema");
            Assert.AreEqual(odbijen, result is ViewResult);
        }

        // MC/DC: D || E: tutor ne postoji, nije tutor, ispravan tutor
        [TestMethod]
        [DataRow("nema", true)]
        [DataRow("s2", true)]
        [DataRow("t1", false)]
        public async Task Mcdc_ProvjeraTutora(string tutorId, bool notFound)
        {
            using var baza = new ApplicationDbContext(Opcije(
                Osoba("t1", Uloga.Tutor), Osoba("s2", Uloga.Student)));
            var result = await Kontroler(baza, Uloga.Student).OdaberiTermin(tutorId);
            Assert.AreEqual(notFound, result is NotFoundResult);
        }

        // MC/DC: subota || nedjelja: svaki uslov nezavisno uključuje doplatu
        [TestMethod]
        [DataRow(DayOfWeek.Saturday, 120.0)]
        [DataRow(DayOfWeek.Sunday, 120.0)]
        [DataRow(DayOfWeek.Wednesday, 100.0)]
        public async Task Mcdc_Vikend(DayOfWeek dan, double ocekivano)
        {
            var r = await Izvrsi(NoviTermin(1, Sljedeci(dan)));
            Assert.AreEqual(ocekivano, r.Cijene[1], 0.001);
        }

        // Loop coverage: 0, 1, 2 i 10 prolaza kroz petlju
        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(10)]
        public async Task Loop_RazlicitBrojTermina(int broj)
        {
            var termini = Enumerable.Range(1, broj)
                .Select(i => (object)NoviTermin(i, Sljedeci(DayOfWeek.Wednesday).AddMinutes(i)))
                .ToArray();
            var r = await Izvrsi(termini);
            Assert.AreEqual(broj, r.Termini.Count);
            Assert.AreEqual(broj, r.Cijene.Count);
        }

        // Data flow coverage: cijena: definicija *1.20 koristi se u *0.90
        [TestMethod]
        public async Task DataFlow_VikendPaOnline()
        {
            var r = await Izvrsi(NoviTermin(1, Sljedeci(DayOfWeek.Saturday), TipInstrukcija.Online));
            Assert.AreEqual(108, r.Cijene[1], 0.001);
        }

        // Data flow coverage: cijena: početna definicija koristi se u *0.90
        [TestMethod]
        public async Task DataFlow_PocetnaPaOnline()
        {
            var r = await Izvrsi(NoviTermin(1, Sljedeci(DayOfWeek.Wednesday), TipInstrukcija.Online));
            Assert.AreEqual(90, r.Cijene[1], 0.001);
        }

        // Data flow coverage: cijena: definicija prije last-minute koristi se u *0.85
        [TestMethod]
        public async Task DataFlow_LastMinute()
        {
            var datum = DateTime.Now.AddHours(2);
            var r = await Izvrsi(NoviTermin(1, datum));
            Assert.AreEqual(Math.Round(100 * VikendFaktor(datum) * 0.85, 2), r.Cijene[1], 0.001);
        }

        // Data flow coverage: varijable se ponovo definišu u svakoj iteraciji (cijena se ne prenosi)
        [TestMethod]
        public async Task DataFlow_DvaTermina_NezavisneCijene()
        {
            var r = await Izvrsi(NoviTermin(1, Sljedeci(DayOfWeek.Saturday)),
                NoviTermin(2, Sljedeci(DayOfWeek.Wednesday)));
            Assert.AreEqual(120, r.Cijene[1], 0.001);
            Assert.AreEqual(100, r.Cijene[2], 0.001);
        }

        // Path coverage: bazna putanja P6: 1-2-5-6-8-9-22-23 (nema termina)
        [TestMethod]
        public async Task Path_P6_NemaTermina()
        {
            var r = await Izvrsi();
            Assert.AreEqual(0, r.Termini.Count);
            Assert.AreEqual(0, r.Cijene.Count);
        }

        // Path coverage: bazna putanja P8: predmet postoji, bez popusta i doplate
        [TestMethod]
        public async Task Path_P8_PredmetPostoji()
        {
            var r = await Izvrsi(new Predmet { id = 1, naziv = "Fizika" },
                NoviTermin(1, Sljedeci(DayOfWeek.Wednesday), predmet: 1));
            Assert.AreEqual("Fizika", r.Predmeti[1]);
            Assert.AreEqual(100, r.Cijene[1], 0.001);
        }
    }
}
