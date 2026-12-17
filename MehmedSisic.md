# Verifikacija i validacija softvera – Projektni zadatak II dio

**Student:** Mehmed Šišić
**Odabrana metoda:** `StudentController.OdaberiTermin(string tutorId)` (`Earn&Learn/Controllers/StudentController.cs`)

## Odabir metode i obrazloženje

Metoda `OdaberiTermin` priprema stranicu na kojoj student (ili tutor kao student) bira slobodan termin kod odabranog tutora. Sadrži:

- **`if` iskaze** sa složenim uslovima (`||`, `&&`) za provjeru uloga i postojanja tutora,
- **petlju** (`foreach`) nad slobodnim terminima,
- upite prema bazi i građenje rječnika `terminPredmeti` (id termina → naziv predmeta).

Ciklomatska kompleksnost je iznad traženog minimuma 7, pa **metoda nije proširivana** dodatnim `if` iskazima ili petljama.

---

## 1. McCabe metrika i kontrolni graf

### 1.1 Čvorovi odlučivanja

| # | Konstrukcija u kodu | Vrsta | Doprinos |
|---|---|---|---|
| 1 | `if (student == null \|\| (student.Uloga != Student && student.Uloga != Tutor))` – `if` | uslov | +1 |
| 2 | isti iskaz – operator `\|\|` | kratki spoj | +1 |
| 3 | isti iskaz – operator `&&` | kratki spoj | +1 |
| 4 | `if (tutor == null \|\| tutor.Uloga != Tutor)` – `if` | uslov | +1 |
| 5 | isti iskaz – operator `\|\|` | kratki spoj | +1 |
| 6 | `foreach (var t in termini)` | petlja | +1 |
| 7 | `if (t.idPredmeta.HasValue)` | uslov | +1 |
| 8 | `p?.naziv ?? "—"` – operator `??` | null-coalescing | +1 |
| | **Ukupno predikata P** | | **8** |

### 1.2 Proračun

- **V(G) = P + 1 = 8 + 1 = 9**
- **V(G) = E − N + 2 = 26 − 19 + 2 = 9** (E = 26 grana, N = 19 čvorova; sve `return` naredbe spojene su u jedan izlazni čvor 19)
- **V(G) = broj regiona planarnog grafa = 9**

(Brojevi E, N i P izračunati su skriptom iz iste liste čvorova i grana po kojoj je graf nacrtan, a predikati su neovisno prebrojani i direktno iz izvornog koda.)

### 1.3 Varijante brojanja

| Varijanta | V(G) | Napomena |
|---|---|---|
| Klasični McCabe, eksplicitni tok tijela metode | **9** | Osnovna vrijednost, prikazana grafom |
| + operator `?.` (`p?.naziv`) | 10 | `?.` je skriveno grananje (p je null / nije null) |
| + `&&` u LINQ lambdi (2 u `Where`) | 11 | Svaki dodatni uslov u `&&` je posebna odluka |
| + `?.` i `&&` u lambdi | 12 | Najstroži način brojanja |

U grafu je `p?.naziv ?? "—"` prikazan jednim čvorom (14), jer `??` ispituje rezultat izraza `p?.naziv`, a lambda u upitu se izvršava unutar LINQ-a i nije crtana.

### 1.4 Kontrolni graf

Crveno su `return` čvorovi, žuti rombovi su čvorovi odlučivanja, zeleno su ulaz i izlaz.

![Kontrolni graf OdaberiTermin()](OdaberiTermin_CFG.png)

<details>
<summary>Isti graf kao Mermaid (prikazuje se na GitHub-u)</summary>

```mermaid
flowchart TD
  n1(["1: ulaz<br/>student = GetUserAsync(User)"])
  n2{"2: student == null ?"}
  n3{"3: student.Uloga != Student ?"}
  n4{"4: student.Uloga != Tutor ?"}
  n5["5: return View(PristupOdbijen)"]
  n6["6: tutor = Users.FindAsync(tutorId)"]
  n7{"7: tutor == null ?"}
  n8{"8: tutor.Uloga != Tutor ?"}
  n9["9: return NotFound()"]
  n10["10: termini = upit (Where, OrderBy, ToListAsync)<br/>terminPredmeti = new Dictionary"]
  n11{"11: foreach: ima li sljedeceg termina t ?"}
  n12{"12: t.idPredmeta.HasValue ?"}
  n13["13: p = Predmet.FindAsync(..)"]
  n14{"14: p?.naziv != null ?  (??)"}
  n15["15: terminPredmeti[t.id] = p.naziv"]
  n16["16: terminPredmeti[t.id] = '-'"]
  n17["17: ViewBag.Tutor = tutor<br/>ViewBag.TerminPredmeti = terminPredmeti"]
  n18["18: return View(termini)"]
  n19(["19: kraj"])
  n1 --> n2
  n2 -->|da| n5
  n2 -->|ne| n3
  n3 -->|da| n4
  n3 -->|ne| n6
  n4 -->|da| n5
  n4 -->|ne| n6
  n5 --> n19
  n6 --> n7
  n7 -->|da| n9
  n7 -->|ne| n8
  n8 -->|da| n9
  n8 -->|ne| n10
  n9 --> n19
  n10 --> n11
  n11 -->|da| n12
  n11 -->|ne| n17
  n12 -->|da| n13
  n12 -->|ne| n11
  n13 --> n14
  n14 -->|da| n15
  n14 -->|ne| n16
  n15 --> n11
  n16 --> n11
  n17 --> n18
  n18 --> n19
```

</details>

### 1.5 Poređenje s Code Metrics alatom

Code Metrics (Visual Studio → Calculate Code Metrics for Solution), red `StudentController → OdaberiTermin(string) : Task<IActionResult>`:

| Metrika | Ručni proračun | Code Metrics |
|---|---|---|
| Cyclomatic Complexity | 9 (12 po najstrožem brojanju) | **12** |
| Maintainability Index | – | **52** |
| Class Coupling | – | **26** |
| Lines of Source code | – | **32** |
| Lines of Executable code | – | **16** |

![Code Metrics za OdaberiTermin](slike/code-metrics-odaberitermin.png)

**Poređenje i objašnjenje razlike.** Ručno dobijeno V(G) = 9 je za 3 manje od vrijednosti koju prijavljuje alat (12). Razlika se potpuno objašnjava skrivenim grananjima iz tabele 1.3:

- +1 za operator `?.` (`p?.naziv`),
- +2 za dva operatora `&&` unutar lambde u `Where(...)`.

9 + 1 + 2 = 12, što je tačno vrijednost iz Code Metrics. Zaključak: alat broji svaki uslovni operator u izvornom kodu, uključujući lambde i `?.`, dok klasični McCabe nad eksplicitnim tokom tijela metode daje donju granicu. Kontrolni graf (9) i alat (12) se dakle ne kose, nego mjere nešto različito.

### 1.6 Diskusija kvaliteta koda kroz metrike

- **Kompleksnost je na granici.** Ručno V(G) = 9 spada u "jednostavne" metode (SEI: 1–10), ali Code Metrics prijavljuje 12, što je već "umjereno složena" metoda s umjerenim rizikom. Za metodu od samo 16 izvršnih linija to je visoka gustina odluka: skoro svaka druga linija je grananje.
- **Maintainability Index = 52** je u zelenom području (u Visual Studiju: zeleno 20–100, žuto 10–19, crveno 0–9), dakle metoda se ne smatra problematičnom. Ipak je daleko od vrha skale, a to je posljedica kompleksnosti, linija koda i spregnutosti.
- **Class Coupling = 26** je visok za metodu ovolike dužine. Metoda je vezana za `UserManager`, `ApplicationDbContext`, entitete (`Korisnik`, `Termin`, `Predmet`), enume i MVC tipove (`IActionResult`, `ViewBag`), što je posljedica miješanja autorizacije, pristupa bazi i pripreme prikaza u jednoj metodi.
- **Više odgovornosti u jednoj metodi.** Metoda provjerava autorizaciju, učitava tutora, učitava termine, gradi rječnik naziva predmeta i popunjava `ViewBag`. To krši princip jedne odgovornosti i podiže spregu (Class Coupling prema `UserManager`, `ApplicationDbContext`, enumima).
- **Upiti u petlji (N+1).** Za svaki termin s predmetom šalje se poseban upit `Predmet.FindAsync`. To nije vidljivo u McCabe metrici, ali jako utiče na performanse (tema za code tuning, 3. dio).
- **Ponavljanje i "magični" stringovi.** Provjera uloga `Student`/`Tutor` i stringovi `"PristupOdbijen"` i `"—"` direktno su u kodu, a rezultat se predaje preko netipiziranog `ViewBag`-a, što smanjuje čitljivost i Maintainability Index.

---

## 2. White box testiranje

### 2.1 Testirana metoda

```csharp
[AllowAnonymous]
public async Task<IActionResult> OdaberiTermin(string tutorId)
{
    var student = await _userManager.GetUserAsync(User);
    if (student == null || (student.Uloga != Uloga.Student && student.Uloga != Uloga.Tutor))
        return View("PristupOdbijen");

    var tutor = await _context.Users.FindAsync(tutorId);
    if (tutor == null || tutor.Uloga != Uloga.Tutor)
        return NotFound();

    var termini = await _context.Termin
        .Where(t => t.idTutora == tutorId
                 && t.status == StatusTermina.Slobodan
                 && t.datumIVrijeme >= DateTime.Now)
        .OrderBy(t => t.datumIVrijeme)
        .ToListAsync();

    var terminPredmeti = new Dictionary<int, string>();
    foreach (var t in termini)
    {
        if (t.idPredmeta.HasValue)
        {
            var p = await _context.Predmet.FindAsync(t.idPredmeta.Value);
            terminPredmeti[t.id] = p?.naziv ?? "—";
        }
    }

    ViewBag.Tutor = tutor;
    ViewBag.TerminPredmeti = terminPredmeti;
    return View(termini);
}
```

Oznake koje koristim u testovima: **A** = `student == null`, **B** = `student.Uloga != Student`, **C** = `student.Uloga != Tutor`, **D** = `tutor == null`, **E** = `tutor.Uloga != Tutor`, **L1/L2/L3** = tri uslova u lambdi `Where`.

### 2.2 Primjenjivost white box tehnika

| Tehnika | Primjenjiva? | Obrazloženje |
|---|---|---|
| Pokrivenost naredbi (statement) | Da | Svaka naredba mora biti izvršena bar jednom |
| Pokrivenost grana (branch/decision) | Da | Postoje 3 `if`, `foreach` i `??` koji grananju tok |
| Pokrivenost uslova (condition) | Da | Odluke 1, 2 i lambda su složene (`\|\|`, `&&`) |
| Condition/decision | Da | Obuhvaćeno kombinacijom prethodne dvije tehnike |
| MC/DC | Da | Odluka 1 (3 uslova), Odluka 2 (2 uslova), lambda (3 uslova) |
| Višestruka pokrivenost uslova | Da | Zbog kratkog spoja ima samo 4 izvodljive kombinacije za Odluku 1, 3 za Odluku 2 i 4 za lambdu, i sve su pokrivene |
| Pokrivenost putanja (osnovne putanje) | Da | V(G) = 9, pa je potrebno 9 linearno nezavisnih putanja; sve putanje nije moguće zbog petlje |
| Testiranje petlji | Da | Jedna jednostavna `foreach` petlja |
| Ugniježdene i povezane petlje | **Ne** | Metoda ima samo jednu petlju |
| Testiranje toka podataka (data flow) | Da | Varijable `tutor`, `terminPredmeti`, `p` imaju definicije i upotrebe u različitim granama |

**Neizvodljiv slučaj.** U izrazu `p?.naziv ?? "—"` lijevi operand je `null` samo kada je `p == null`, jer je `Predmet.naziv` obavezno (non-nullable) polje. Slučaj "predmet postoji, a naziv je null" ne može nastati i zato nije testiran.

**MC/DC napomena.** Zbog kratkog spoja (`||`, `&&`) uslovi koji se ne evaluiraju su maskirani, pa je korišten tzv. masking MC/DC. Za Odluku 1 su dovoljna n + 1 = 4 testa.

### 2.3 Osnovne putanje (basis path testing)

Čvorovi se odnose na kontrolni graf iz odjeljka 1.4. Svaka putanja uvodi bar jednu novu granu u odnosu na prethodne, što je provjereno skriptom. Zajedno pokrivaju svih 26 grana i svih 19 čvorova grafa.

| Putanja | Čvorovi | Slučaj | Test |
|---|---|---|---|
| BP1 (osnovna) | 1-2-3-6-7-8-10-11-17-18-19 | Student, valjan tutor, 0 termina | `StudentValjanTutorBezTermina`, `PetljaSaNTermina(0)` |
| BP2 | 1-2-5-19 | Anonimni korisnik | `AnonimniKorisnik` |
| BP3 | 1-2-3-4-6-7-8-10-11-17-18-19 | Korisnik je Tutor | `TutorKaoKorisnik` |
| BP4 | 1-2-3-4-5-19 | SystemManager | `SystemManager` |
| BP5 | 1-2-3-6-7-9-19 | Tutor ne postoji | `NepostojeciTutor` |
| BP6 | 1-2-3-6-7-8-9-19 | Id nije tutor | `IdKorisnikaKojiNijeTutor` |
| BP7 | …10-11-12-11-17-18-19 | Termin bez predmeta | `TerminBezPredmeta` |
| BP8 | …10-11-12-13-14-15-11-17-18-19 | Termin s postojećim predmetom | `TerminSaPostojecimPredmetom` |
| BP9 | …10-11-12-13-14-16-11-17-18-19 | Predmet ne postoji, upisuje se "—" | `TerminSaNepostojecimPredmetom` |

### 2.4 Pregled testova po tehnikama

| Test | Glavna tehnika |
|---|---|
| `AnonimniKorisnik_VracaPristupOdbijen` | MC/DC (A), grane |
| `StudentValjanTutorBezTermina_VracaPrazanPrikaz` | MC/DC (B), naredbe, petlja 0× |
| `SystemManager_VracaPristupOdbijen` | MC/DC (B i C), grane |
| `TutorKaoKorisnik_NastavljaIzvrsavanje` | MC/DC (C), uslovi |
| `NepostojeciTutor_VracaNotFound` | MC/DC (D), grane |
| `IdKorisnikaKojiNijeTutor_VracaNotFound` | MC/DC (E), uslovi |
| `FilterTermina_VracaSamoSlobodneBuduceTermineTutora` | MC/DC i višestruka pokrivenost uslova lambde |
| `ViseTermina_SortiranoPoDatumuRastuce` | Naredbe (`OrderBy`) |
| `PetljaSaNTermina_RjecnikImaNUnosa` (0, 1, 2, 5) | Testiranje petlji |
| `TerminBezPredmeta_NijeURjecniku` | Grane (Odluka 3 = false) |
| `TerminSaPostojecimPredmetom_RjecnikSadrziNaziv` | Grane (Odluka 3 = true, `??` lijevo) |
| `TerminSaNepostojecimPredmetom_RjecnikSadrziCrticu` | Grane (`??` desno) |
| `MjesaniTermini_RjecnikOdgovaraSvakojGrani` | Tok podataka (`terminPredmeti`) |

Ukupno 13 testnih metoda, odnosno 16 testnih slučajeva (zbog 4 `DataRow` slučaja).

### 2.5 Kod testova

Datoteka: `Earn&Learn.Tests/StudentControllerOdaberiTerminTests.cs`. Prije svakog testa komentar navodi white box metodu i konkretan slučaj.

```csharp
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
```

### 2.6 Rezultati izvršavanja

Pokretanje: Visual Studio → Test → Run All Tests, pregled u Test Exploreru.

| | Vrijednost |
|---|---|
| Testovi u grupi `StudentControllerOdaberiTerminTests` | 16 |
| Prošlo / palo / preskočeno | **16 / 0 / 0** |
| Ukupno u rješenju (svi testovi projekta) | 808 prošlo, 0 palo |
| Pokrivenost `OdaberiTermin`, samo testovi iz ove grupe (Code Coverage) | **100% blokova, 100% linija** |

**Test Explorer** (grupa `StudentControllerOdaberiTerminTests`, svi testovi prolaze):

![Test Explorer](slike/test-explorer-odaberitermin.png)

**Code Coverage** (pokrenuto samo za testove ove grupe; `OdaberiTermin` ima 100% blokova i linija, ostale metode 0%):

![Code Coverage](slike/code-coverage-odaberitermin.png)

Svi testovi prolaze na originalnoj metodi, pa služe kao zaštita ponašanja (regresijski testovi) za code tuning i refaktoring u narednim koracima.

Pokrivenost je izmjerena alatom Visual Studio Code Coverage (u Test Exploreru: desni klik na grupu `StudentControllerOdaberiTerminTests` → Analyze Code Coverage for Selected Tests). Pokrenuti su isključivo testovi iz ove grupe, pa sve ostale metode `StudentController`-a imaju 0%, a `OdaberiTermin` ima 100%. To se poklapa s analizom grafa: devet osnovnih putanja pokriva svih 26 grana i svih 19 čvorova.

---

## 3. Code tuning

Originalna metoda `OdaberiTermin` ostaje nepromijenjena (verzija 1). Svaka tehnika je primijenjena u **novoj metodi** koja nadograđuje prethodnu (`OdaberiTermin2`, `OdaberiTermin3`, `OdaberiTermin4`). Sve nove metode imaju atribut `[NonAction]`, pa nisu dostupne kao web akcije, a pozivaju se samo iz testova.

### 3.1 Uočeni problemi u originalnoj metodi

- **Upit u petlji.** Za svaki termin s predmetom poziva se `_context.Predmet.FindAsync(...)`. `FindAsync` prvo provjerava keš konteksta, pa se predmet koji postoji učitava iz baze jednom, ali za **nepostojeći** predmet svaki poziv ide u bazu. Broj upita raste s brojem termina.
- **Nepotrebno praćenje promjena.** Termini i predmeti se samo čitaju i prikazuju, a EF ih ipak prati (identity map, snapshoti).
- **Učitavanje cijelih entiteta.** Iz `Predmet` se koristi samo `naziv`.

### 3.2 Primijenjene tehnike

| Verzija | Tehnika | Šta se mijenja | Zašto bi trebalo pomoći |
|---|---|---|---|
| `OdaberiTermin2` | **1. Izmještanje posla iz petlje (batching)** | Id-evi predmeta se skupe prije petlje i učitaju **jednim** upitom (`Contains`), a petlja samo traži u rječniku | Broj upita postaje konstantan (3), umjesto 2 + broj termina koji ne pogađaju keš |
| `OdaberiTermin3` | **2. Isključivanje nepotrebnog posla (`AsNoTracking`)** | Upiti za termine i predmete se ne prate | EF ne gradi identity map ni snapshote, manje alokacija |
| `OdaberiTermin4` | **3. Smanjenje količine podataka (projekcija)** | Iz baze se čitaju samo `id` i `naziv`, rezultat se odmah gradi kao rječnik | Manje podataka iz baze i nema materijalizacije cijelih `Predmet` entiteta |

U literaturi o code tuning-u prva tehnika je poznata kao smanjenje posla unutar petlje (*minimizing the work inside loops*). Ostale dvije spadaju u izbjegavanje nepotrebnog posla i smanjenje količine obrađenih podataka.

### 3.3 Kod verzija

**Verzija 2: batching**

```csharp
[NonAction]
public async Task<IActionResult> OdaberiTermin2(string tutorId)
{
    var student = await _userManager.GetUserAsync(User);
    if (student == null || (student.Uloga != Uloga.Student && student.Uloga != Uloga.Tutor))
        return View("PristupOdbijen");

    var tutor = await _context.Users.FindAsync(tutorId);
    if (tutor == null || tutor.Uloga != Uloga.Tutor)
        return NotFound();

    var termini = await _context.Termin
        .Where(t => t.idTutora == tutorId
                 && t.status == StatusTermina.Slobodan
                 && t.datumIVrijeme >= DateTime.Now)
        .OrderBy(t => t.datumIVrijeme)
        .ToListAsync();

    // TEHNIKA 1 - izmještanje rada iz petlje (batching): umjesto jednog upita po terminu,
    // svi potrebni predmeti se učitaju jednim upitom prije petlje.
    var idPredmeta = termini
        .Where(t => t.idPredmeta.HasValue)
        .Select(t => t.idPredmeta!.Value)
        .Distinct()
        .ToList();

    var predmeti = await _context.Predmet
        .Where(x => idPredmeta.Contains(x.id))
        .ToDictionaryAsync(x => x.id);

    var terminPredmeti = new Dictionary<int, string>();
    foreach (var t in termini)
    {
        if (t.idPredmeta.HasValue)
        {
            predmeti.TryGetValue(t.idPredmeta.Value, out var predmet);
            terminPredmeti[t.id] = predmet?.naziv ?? "—";
        }
    }

    ViewBag.Tutor = tutor;
    ViewBag.TerminPredmeti = terminPredmeti;
    return View(termini);
}
```

**Verzija 3: + `AsNoTracking`** (razlike u odnosu na verziju 2: `.AsNoTracking()` na upitima `Termin` i `Predmet`)

```csharp
[NonAction]
public async Task<IActionResult> OdaberiTermin3(string tutorId)
{
    var student = await _userManager.GetUserAsync(User);
    if (student == null || (student.Uloga != Uloga.Student && student.Uloga != Uloga.Tutor))
        return View("PristupOdbijen");

    var tutor = await _context.Users.FindAsync(tutorId);
    if (tutor == null || tutor.Uloga != Uloga.Tutor)
        return NotFound();

    // TEHNIKA 2 - isključivanje praćenja promjena (AsNoTracking): podaci se samo čitaju,
    // pa EF ne mora graditi identity map i snapshote entiteta.
    var termini = await _context.Termin
        .AsNoTracking()
        .Where(t => t.idTutora == tutorId
                 && t.status == StatusTermina.Slobodan
                 && t.datumIVrijeme >= DateTime.Now)
        .OrderBy(t => t.datumIVrijeme)
        .ToListAsync();

    // TEHNIKA 1 (iz verzije 2) - svi potrebni predmeti se učitavaju jednim upitom prije petlje.
    var idPredmeta = termini
        .Where(t => t.idPredmeta.HasValue)
        .Select(t => t.idPredmeta!.Value)
        .Distinct()
        .ToList();

    var predmeti = await _context.Predmet
        .AsNoTracking()
        .Where(x => idPredmeta.Contains(x.id))
        .ToDictionaryAsync(x => x.id);

    var terminPredmeti = new Dictionary<int, string>();
    foreach (var t in termini)
    {
        if (t.idPredmeta.HasValue)
        {
            predmeti.TryGetValue(t.idPredmeta.Value, out var predmet);
            terminPredmeti[t.id] = predmet?.naziv ?? "—";
        }
    }

    ViewBag.Tutor = tutor;
    ViewBag.TerminPredmeti = terminPredmeti;
    return View(termini);
}
```

**Verzija 4: + projekcija** (razlike u odnosu na verziju 3: umjesto `Dictionary<int, Predmet>` gradi se `Dictionary<int, string>` iz projekcije `new { x.id, x.naziv }`)

```csharp
[NonAction]
public async Task<IActionResult> OdaberiTermin4(string tutorId)
{
    var student = await _userManager.GetUserAsync(User);
    if (student == null || (student.Uloga != Uloga.Student && student.Uloga != Uloga.Tutor))
        return View("PristupOdbijen");

    var tutor = await _context.Users.FindAsync(tutorId);
    if (tutor == null || tutor.Uloga != Uloga.Tutor)
        return NotFound();

    var termini = await _context.Termin
        .AsNoTracking()
        .Where(t => t.idTutora == tutorId
                 && t.status == StatusTermina.Slobodan
                 && t.datumIVrijeme >= DateTime.Now)
        .OrderBy(t => t.datumIVrijeme)
        .ToListAsync();

    // TEHNIKA 1 (iz verzije 2) - svi potrebni predmeti se učitavaju jednim upitom prije petlje.
    var idPredmeta = termini
        .Where(t => t.idPredmeta.HasValue)
        .Select(t => t.idPredmeta!.Value)
        .Distinct()
        .ToList();

    // TEHNIKA 3 - projekcija: iz baze se učitavaju samo id i naziv predmeta (ne cijeli entiteti),
    // a rezultat se odmah gradi kao rječnik id -> naziv.
    var nazivi = await _context.Predmet
        .AsNoTracking()
        .Where(x => idPredmeta.Contains(x.id))
        .Select(x => new { x.id, x.naziv })
        .ToDictionaryAsync(x => x.id, x => x.naziv);

    var terminPredmeti = new Dictionary<int, string>();
    foreach (var t in termini)
    {
        if (t.idPredmeta.HasValue)
        {
            terminPredmeti[t.id] = nazivi.TryGetValue(t.idPredmeta.Value, out var naziv) ? naziv : "—";
        }
    }

    ViewBag.Tutor = tutor;
    ViewBag.TerminPredmeti = terminPredmeti;
    return View(termini);
}
```

Napomena uz verziju 4: `Predmet.naziv` je obavezno polje, pa je `naziv` uvijek različit od `null`. Zato je `predmet?.naziv ?? "—"` zamijenjeno običnim ternarnim izrazom (`TryGetValue ? naziv : "—"`) bez promjene ponašanja.

### 3.4 Provjera da tuning nije promijenio ponašanje

Datoteka `StudentControllerOdaberiTerminTuningTests.cs` (klasa `StudentControllerOdaberiTerminTuningTests`) za svaku od verzija 2, 3 i 4 provjerava:

- mješoviti podaci (30 termina: s predmetom, bez predmeta, s nepostojećim predmetom): isti termini istim redoslijedom, isti rječnik, isti tutor kao u originalu,
- tutor bez termina: prazan model i rječnik,
- anonimni korisnik: pogled `PristupOdbijen`,
- nepostojeći tutor: `NotFound`.

To je 4 scenarija × 3 verzije = 12 testnih slučajeva. Originalna metoda je i dalje pokrivena prethodnih 16 testova iz odjeljka 2.

| | Vrijednost |
|---|---|
| Testovi ekvivalentnosti prošli / pali | **12 / 0** (u Test Exploreru je ukupno 821 testova uspješno: 808 ranijih + 12 testova ekvivalentnosti + 1 benchmark) |

### 3.5 Mjerenje vremena i memorije

**Metodologija** (test `Benchmark_OriginalIVerzije2Do4` u istoj datoteci):

- opterećenje: 100 termina i 20 predmeta (svaki 10. termin bez predmeta, svaki 13. s nepostojećim predmetom),
- 30 poziva zagrijavanja po verziji (JIT i keš upita), zatim **1000 mjerenih poziva po verziji** (10 serija × 100 poziva),
- u svakoj seriji mjere se sve 4 verzije, a redoslijed se rotira da bi se smanjio uticaj redoslijeda,
- prije svakog mjerenja pokreće se `GC.Collect()`,
- vrijeme: `Stopwatch.GetTimestamp()`, memorija: `GC.GetTotalAllocatedBytes(true)`,
- svaki poziv koristi **novi `DbContext`**, kao što bi ga imao svaki web zahtjev.

**Rezultati** (izlaz testa, 1000 poziva po verziji):

| Verzija | Ukupno (ms) | Po pozivu (µs) | Alocirano po pozivu (KB) |
|---|---|---|---|
| `OdaberiTermin` (original) | 9237,3 | 9237,3 | 544,6 |
| `OdaberiTermin2` (batching) | 3119,7 | 3119,7 | 233,7 |
| `OdaberiTermin3` (+ `AsNoTracking`) | 1889,4 | 1889,4 | 169,8 |
| `OdaberiTermin4` (+ projekcija) | 1923,8 | 1923,8 | 174,1 |

Kolone "Ukupno" i "Po pozivu" su brojčano jednake jer je mjereno tačno 1000 poziva (ukupno ms podijeljeno s 1000 poziva daje ms po pozivu, a to pomnoženo s 1000 daje µs po pozivu, pa su brojke iste).

![Rezultati benchmarka](slike/benchmark-rezultati.png)

**Poboljšanje u odnosu na original:**

| Verzija | Vrijeme | Ubrzanje | Memorija |
|---|---|---|---|
| `OdaberiTermin2` | −66,2% | 2,96× | −57,1% |
| `OdaberiTermin3` | −79,5% | 4,89× | −68,8% |
| `OdaberiTermin4` | −79,2% | 4,80× | −68,0% |

**Diskusija rezultata:**

- **Tehnika 1 (batching) je dala najveći pojedinačni skok.** Vrijeme je palo za 66%, a alokacija za 57%. U ovom opterećenju (100 termina, od toga 90 s predmetom) originalna metoda šalje **25 upita** `FindAsync` prema bazi (18 različitih postojećih predmeta + 7 termina s nepostojećim predmetom, jer se nepostojeći predmet nikad ne kešira), a preostalih 65 pronalazi u kešu konteksta. Verzije 2 do 4 šalju jedan upit. Ovo potvrđuje očekivanje iz tabele 3.2.
- **Tehnika 2 (`AsNoTracking`) je dala drugi najveći dobitak.** Nad verzijom 2 vrijeme je palo još za 39%, a memorija za 27%. EF više ne gradi identity map ni snapshote za 100 termina i učitane predmete.
- **Tehnika 3 (projekcija) u ovom mjerenju nije donijela poboljšanje.** Verzija 4 je za 1,8% sporija i alocira 2,5% više od verzije 3, što je vjerovatno u okvirima mjerne greške (varijansu između ponavljanja nisam posebno mjerio). Objašnjenje je u modelu: `Predmet` ima samo dvije kolone (`id` i `naziv`), a projekcija uzima obje, pa **nema podataka koje bi mogla izostaviti**. Dodatno se stvara anonimni objekat za svaki red. Dobit bi se pojavila tek kod entiteta s mnogo kolona ili velikim poljima.
- **Zaključak.** Najbolja verzija je `OdaberiTermin3`: najbrža je i najmanje alocira, a jednostavnija je od verzije 4. Mjerenje je pokazalo da ne treba pretpostavljati da svaka tehnika pomaže. Za refaktoring (korak 4) kao polaznu tačku koristim verziju 3.

**Ograničenja mjerenja:**

- Testovi koriste **InMemory bazu**, koja nema mrežnu latenciju ni SQL izvršavanje. Zato se vidi samo trošak koda i alokacija, a prava dobit od manjeg broja upita je u stvarnoj bazi (MySQL/SQLite) veća nego u ovom mjerenju.
- Mjerenje je zavisno od računara i trenutnog opterećenja, pa se apsolutne vrijednosti razlikuju, a značajan je odnos među verzijama.
- `GC.GetTotalAllocatedBytes` broji alokacije cijelog procesa, ali se test izvršava gotovo isključivo na jednoj niti.

### 3.6 McCabe metrika i indeks održavanja prije i poslije

![Code Metrics za sve verzije](slike/code-metrics-sve-verzije.png)

| Metoda | McCabe, ručno (tijelo) | McCabe, ručno (strogo) | Cyclomatic Complexity (alat) | Maintainability Index | Class Coupling | Linije koda | Izvršne linije |
|---|---|---|---|---|---|---|---|
| `OdaberiTermin` (original) | 9 | 12 | **12** | **52** | 26 | 32 | 16 |
| `OdaberiTermin2` (batching) | 9 | 12 | **12** | **48** | 28 | 51 | 22 |
| `OdaberiTermin3` (+ `AsNoTracking`) | 9 | 12 | **12** | **48** | 28 | 47 | 22 |
| `OdaberiTermin4` (+ projekcija) | 9 | 11 | **11** | **47** | 28 | 47 | 23 |

**Poređenje s ručnim proračunom.** Vrijednosti koje je prijavio Code Metrics tačno se poklapaju s ručnim "strogim" brojanjem (12, 12, 12 i 11), što potvrđuje da alat broji i `?.`, i `??`, i `&&` unutar lambdi.

**Diskusija:**

- **McCabe se nije poboljšao.** Tehnike 1 i 2 ne diraju nijedan uslov ni petlju, pa je kompleksnost ostala 12. Jedino je verzija 4 pala na 11, jer su operatori `?.` i `??` zamijenjeni jednim ternarnim izrazom. Code tuning ne cilja logiku grananja, nego brzinu i potrošnju memorije, pa je ovo očekivan rezultat.
- **Indeks održavanja je malo pao**, sa 52 na 48 (verzije 2 i 3) i 47 (verzija 4). Razlog je što su metode duže (izvršne linije 16 → 22/23, linije koda 32 → 47/51) i što je Class Coupling porastao sa 26 na 28, dok CC nije pao. Sve vrijednosti su i dalje u zelenom području (≥ 20), pa metode nisu postale problematične, ali nisu ni preglednije.
- **Class Coupling je porastao za 2** (26 → 28). Nove verzije koriste dodatne tipove (npr. kolekcije za id-eve i rječnik predmeta te dodatne LINQ/EF pozive), pa je metoda vezana za više tipova.
- **Zaključak.** Ubrzanje iz odjeljka 3.5 plaćeno je blagim padom održivosti (MI −4 do −5) i većim brojem linija. Upravo to opravdava sljedeći korak: refaktoring treba da vrati (i poboljša) MI i smanji CC i spregu, a da zadrži brzinu verzije 3.

---

## 4. Refaktoring

Polazna tačka je `OdaberiTermin3`, najbrža verzija nakon code tuning-a (odjeljak 3.5). Cilj refaktoringa je poboljšati metrike (CC, Maintainability Index, čitljivost), a zadržati i ponašanje i brzinu. Kao i kod tuning-a, svaka iteracija je nova metoda (`OdaberiTermin5`, `6`, `7`), pa se uticaj svake promjene može izmjeriti zasebno.

### 4.1 Uočeni problemi u polaznoj metodi

Problemi su imenovani kao *code smells* iz predavanja o refaktoringu (Fowler, McConnell):

- **A routine is too long** (rutina je preduga): provjera pristupa, učitavanje termina, učitavanje predmeta i građenje rječnika naziva nalaze se u jednom tijelu, a metoda ima visoku ciklomatsku kompleksnost (12).
- **Složeni logički izrazi:** `student == null || (student.Uloga != Student && student.Uloga != Tutor)` otežava čitanje i svaki operator doprinosi kompleksnosti.
- **Magični literali:** `"PristupOdbijen"` i `"—"` pojavljuju se kao goli stringovi u kodu.
- **A loop is too long or too deeply nested:** petlja s ugniježdenim `if`-om i izrazom `?.` + `??` za nešto što se može izraziti jednostavnije.

Prema strategijama refaktoringa iz predavanja, visoko kompleksni moduli se označavaju na osnovu metrika (npr. McCabe), što je i razlog odabira ove metode.

### 4.2 Checklista za refaktoring: promjene po stavkama

Stavke su preuzete iz checklista za refaktoring iz predavanja (*CHECKLIST: Data Level / Statement Level / Routine Level Refactorings*), a kolona "Nivo" pokazuje kojem nivou stavka pripada.

| # | Promjena u kodu | Stavka checkliste | Nivo | Iteracija |
|---|---|---|---|---|
| 1 | Konstante `PogledPristupOdbijen` i `NepoznatNazivPredmeta` umjesto literala | *Replace a magic number with a named constant* | Podaci | 1 (`OdaberiTermin5`) |
| 2 | `ImaPristup(student)` i `JeTutor(tutor)` umjesto složenih uslova u `if`-u | *Move a complex boolean expression into a well-named boolean function* | Iskazi | 1 (`OdaberiTermin5`) |
| 3 | `UcitajSlobodneTermineAsync(tutorId)` izdvojen iz glavne metode | *Extract a routine* | Metoda | 2 (`OdaberiTermin6`) |
| 4 | `UcitajPredmetePoIdAsync(termini)` izdvojen iz glavne metode | *Extract a routine* | Metoda | 2 (`OdaberiTermin6`) |
| 5 | Parametar lambde `x` preimenovan u `p` (u `UcitajPredmetePoIdAsync`) | *Rename a variable with a clearer or more informative name* | Podaci | 2 (`OdaberiTermin6`) |
| 6 | `NapraviRjecnikNaziva`: petlja `foreach` + `if` + `TryGetValue` zamijenjena jednim `ToDictionary` izrazom i izdvojena u metodu | *Extract a routine* i *Substitute a simple algorithm for a complex algorithm* | Metoda | 3 (`OdaberiTermin7`) |
| 7 | `NazivPredmeta` zamjenjuje izraz `?.` + `??` jasnom funkcijom s ternarnim izrazom | *Replace an expression with a routine* | Podaci | 3 (`OdaberiTermin7`) |

**Stavke checkliste koje nisu primijenjene** jer ih metoda ne zahtijeva: *Decompose a boolean expression* (uslovi su premješteni u funkcije, pa nisu potrebne posredne varijable), *Return as soon as you know the answer* (metoda već izlazi odmah pri odbijanju pristupa), *Convert a data primitive to a class* i *Convert a long routine to a class* (metoda nije dovoljno velika da to opravda), te stavke na nivou klase i interfejsa (npr. *Move a routine to another class*), jer bi mijenjale arhitekturu kontrolera, a to prelazi okvir zadatka.

**Sigurnost refaktoringa (prema predavanju).** Refaktoring je rađen u tri male iteracije, a svaka je nova metoda (`OdaberiTermin5`, `6`, `7`), pa se original i tuning verzija ne diraju i uvijek se može vratiti na prethodno stanje. Nakon svake iteracije pokreću se isti testovi ekvivalentnosti (odjeljak 4.4), tj. kompajlira se i testira prije sljedećeg refaktoringa. Refaktoring ne mijenja ponašanje, što dokazuju testovi, a performanse se ponovo mjere (odjeljak 4.5).

**Ekvivalentnost uslova u promjeni 2** (De Morgan): `student == null || (U != Student && U != Tutor)` jednako je `!(student != null && (U == Student || U == Tutor))`, što je tačno negacija `ImaPristup`. Isto vrijedi za `tutor == null || tutor.Uloga != Tutor` i `!JeTutor(tutor)`.

### 4.3 Kod refaktorisanih verzija

```csharp
// ---------- REFAKTORING, iteracija 1: OdaberiTermin5 ----------
// Replace a magic number with a named constant + Move a complex boolean expression into a well-named boolean function

private const string PogledPristupOdbijen = "PristupOdbijen";
private const string NepoznatNazivPredmeta = "—";

private static bool ImaPristup(Korisnik? korisnik) =>
    korisnik != null && (korisnik.Uloga == Uloga.Student || korisnik.Uloga == Uloga.Tutor);

private static bool JeTutor(Korisnik? korisnik) =>
    korisnik != null && korisnik.Uloga == Uloga.Tutor;

[NonAction]
public async Task<IActionResult> OdaberiTermin5(string tutorId)
{
    var student = await _userManager.GetUserAsync(User);
    if (!ImaPristup(student))
        return View(PogledPristupOdbijen);

    var tutor = await _context.Users.FindAsync(tutorId);
    if (!JeTutor(tutor))
        return NotFound();

    var termini = await _context.Termin
        .AsNoTracking()
        .Where(t => t.idTutora == tutorId
                 && t.status == StatusTermina.Slobodan
                 && t.datumIVrijeme >= DateTime.Now)
        .OrderBy(t => t.datumIVrijeme)
        .ToListAsync();

    var idPredmeta = termini
        .Where(t => t.idPredmeta.HasValue)
        .Select(t => t.idPredmeta!.Value)
        .Distinct()
        .ToList();

    var predmeti = await _context.Predmet
        .AsNoTracking()
        .Where(x => idPredmeta.Contains(x.id))
        .ToDictionaryAsync(x => x.id);

    var terminPredmeti = new Dictionary<int, string>();
    foreach (var t in termini)
    {
        if (t.idPredmeta.HasValue)
        {
            predmeti.TryGetValue(t.idPredmeta.Value, out var predmet);
            terminPredmeti[t.id] = predmet?.naziv ?? NepoznatNazivPredmeta;
        }
    }

    ViewBag.Tutor = tutor;
    ViewBag.TerminPredmeti = terminPredmeti;
    return View(termini);
}

// ---------- REFAKTORING, iteracija 2: OdaberiTermin6 ----------
// Extract a routine: učitavanje termina i predmeta u zasebne metode (+ Rename a variable: x -> p)

private async Task<List<Termin>> UcitajSlobodneTermineAsync(string tutorId)
{
    return await _context.Termin
        .AsNoTracking()
        .Where(t => t.idTutora == tutorId
                 && t.status == StatusTermina.Slobodan
                 && t.datumIVrijeme >= DateTime.Now)
        .OrderBy(t => t.datumIVrijeme)
        .ToListAsync();
}

private async Task<Dictionary<int, Predmet>> UcitajPredmetePoIdAsync(List<Termin> termini)
{
    var idPredmeta = termini
        .Where(t => t.idPredmeta.HasValue)
        .Select(t => t.idPredmeta!.Value)
        .Distinct()
        .ToList();

    return await _context.Predmet
        .AsNoTracking()
        .Where(p => idPredmeta.Contains(p.id))
        .ToDictionaryAsync(p => p.id);
}

[NonAction]
public async Task<IActionResult> OdaberiTermin6(string tutorId)
{
    var student = await _userManager.GetUserAsync(User);
    if (!ImaPristup(student))
        return View(PogledPristupOdbijen);

    var tutor = await _context.Users.FindAsync(tutorId);
    if (!JeTutor(tutor))
        return NotFound();

    var termini = await UcitajSlobodneTermineAsync(tutorId);
    var predmeti = await UcitajPredmetePoIdAsync(termini);

    var terminPredmeti = new Dictionary<int, string>();
    foreach (var t in termini)
    {
        if (t.idPredmeta.HasValue)
        {
            predmeti.TryGetValue(t.idPredmeta.Value, out var predmet);
            terminPredmeti[t.id] = predmet?.naziv ?? NepoznatNazivPredmeta;
        }
    }

    ViewBag.Tutor = tutor;
    ViewBag.TerminPredmeti = terminPredmeti;
    return View(termini);
}

// ---------- REFAKTORING, iteracija 3: OdaberiTermin7 ----------
// Extract a routine + Substitute a simple algorithm for a complex algorithm + Replace an expression with a routine (građenje rječnika naziva)

private static string NazivPredmeta(Dictionary<int, Predmet> predmeti, int idPredmeta) =>
    predmeti.TryGetValue(idPredmeta, out var predmet) ? predmet.naziv : NepoznatNazivPredmeta;

private static Dictionary<int, string> NapraviRjecnikNaziva(
    List<Termin> termini, Dictionary<int, Predmet> predmeti)
{
    return termini
        .Where(t => t.idPredmeta.HasValue)
        .ToDictionary(t => t.id, t => NazivPredmeta(predmeti, t.idPredmeta!.Value));
}

[NonAction]
public async Task<IActionResult> OdaberiTermin7(string tutorId)
{
    var student = await _userManager.GetUserAsync(User);
    if (!ImaPristup(student))
        return View(PogledPristupOdbijen);

    var tutor = await _context.Users.FindAsync(tutorId);
    if (!JeTutor(tutor))
        return NotFound();

    var termini = await UcitajSlobodneTermineAsync(tutorId);
    var predmeti = await UcitajPredmetePoIdAsync(termini);

    ViewBag.Tutor = tutor;
    ViewBag.TerminPredmeti = NapraviRjecnikNaziva(termini, predmeti);
    return View(termini);
}
```

Konačna glavna metoda (`OdaberiTermin7`) ima samo dva uslova i tri poziva izdvojenih funkcija, a svaka izdvojena funkcija radi jednu stvar.

### 4.4 Provjera da refaktoring nije promijenio ponašanje

Testovi ekvivalentnosti iz odjeljka 3.4 prošireni su verzijama 5, 6 i 7 (`[DataRow(5)]`, `[DataRow(6)]`, `[DataRow(7)]`), pa za svaku od verzija 2 do 7 provjeravaju četiri scenarija (mješoviti podaci, bez termina, anonimni korisnik, nepostojeći tutor): 6 × 4 = 24 testna slučaja.

| | Vrijednost |
|---|---|
| Testovi ekvivalentnosti prošli / pali | **24 / 0** |
| Ukupno u rješenju | **834 prošlo, 0 palo** (808 ranijih + 24 testa ekvivalentnosti + 2 benchmarka) |

![Test Explorer nakon refaktoringa](slike/test-explorer-refaktoring.png)

Svih 24 testova ekvivalentnosti prolazi, što znači da verzije 5, 6 i 7 vraćaju isti rezultat kao original: iste termine istim redoslijedom, isti rječnik naziva predmeta i isti tutor, te isti odgovor za anonimnog korisnika (`PristupOdbijen`) i nepostojećeg tutora (`NotFound`). Refaktoring, dakle, nije promijenio ponašanje metode.

### 4.5 Uticaj na brzinu

Test `Benchmark_Tuning3IRefaktoring` mjeri original, verziju 3 (tuning) i verzije 5, 6 i 7, istom metodologijom kao u odjeljku 3.5 (1000 poziva po verziji).

| Verzija | Ukupno (ms) | Po pozivu (µs) | Alocirano po pozivu (KB) |
|---|---|---|---|
| `OdaberiTermin` (original) | 10893,1 | 10893,1 | 1021,9 |
| `OdaberiTermin3` (tuning) | 2912,4 | 2912,4 | 313,1 |
| `OdaberiTermin5` (refaktoring 1) | 2893,2 | 2893,2 | 312,6 |
| `OdaberiTermin6` (refaktoring 2) | 2863,5 | 2863,5 | 318,5 |
| `OdaberiTermin7` (refaktoring 3) | 2990,2 | 2990,2 | 314,7 |

![Rezultati benchmarka za refaktoring](slike/benchmark-refaktoring.png)

**Promjena u odnosu na original (isto mjerenje):**

| Verzija | Vrijeme | Ubrzanje | Memorija |
|---|---|---|---|
| `OdaberiTermin3` (tuning) | −73,3% | 3,74× | −69,4% |
| `OdaberiTermin5` | −73,4% | 3,77× | −69,4% |
| `OdaberiTermin6` | −73,7% | 3,80× | −68,8% |
| `OdaberiTermin7` | −72,5% | 3,64× | −69,2% |

**Promjena u odnosu na tuning verziju (`OdaberiTermin3`):**

| Verzija | Vrijeme | Memorija |
|---|---|---|
| `OdaberiTermin5` | −0,7% | −0,2% |
| `OdaberiTermin6` | −1,7% | +1,7% |
| `OdaberiTermin7` | +2,7% | +0,5% |

**Diskusija:**

- **Refaktoring je zadržao brzinu tuning verzije.** Sve tri refaktorisane verzije su i dalje oko 3,6 do 3,8 puta brže od originala i troše oko 69% manje memorije. Razlike između verzija 3, 5, 6 i 7 su unutar nekoliko procenata (−1,7% do +2,7% vremena), što je u okvirima mjerne greške, jer sam u odjeljku 3.5 već vidio da se dvije verzije koje rade isto razlikuju za oko 2%. Zaključak je da refaktoring nije ni pomogao ni odmogao brzini, što je i cilj: mijenja se struktura, a ne ponašanje.
- **Izdvajanje metoda nema mjerljivu cijenu.** Verzija 6 uvodi dva dodatna poziva metoda, a verzija 7 dodatne pozive i `ToDictionary`, ali pozivi običnih metoda su jeftini u odnosu na rad s EF kontekstom, pa se trošak ne vidi.
- **Apsolutne vrijednosti se razlikuju od mjerenja u odjeljku 3.5** (original je tada imao 9237,3 ms i 544,6 KB, sada 10893,1 ms i 1021,9 KB). Mjerenje zavisi od računara i trenutnog opterećenja, pa se brojke iz dva pokretanja ne smiju direktno upoređivati. Odnosi unutar jednog pokretanja su pouzdani, a oni se slažu s ranijim mjerenjem: tuning je tada davao 4,9× ubrzanje, a sada 3,7×. Razlog većeg odstupanja u alociranoj memoriji originala nisam utvrdio.
- **Ograničenja** su ista kao u odjeljku 3.5: InMemory baza bez mrežne latencije i mjerenje procesa, a ne samo jedne niti.

### 4.6 Uticaj na metrike (Code Metrics)

Ručno izračunata ciklomatska kompleksnost (strogo brojanje: `?.`, `??`, `&&`, `||`, ternarni operator i `if`/`foreach`):

| Metoda | Ručni CC | Cyclomatic Complexity (alat) | Maintainability Index | Class Coupling | Linije koda | Izvršne linije |
|---|---|---|---|---|---|---|
| `OdaberiTermin` (original) | 12 | **12** | **52** | 26 | 32 | 16 |
| `OdaberiTermin3` (tuning) | 12 | **12** | **48** | 28 | 47 | 22 |
| `OdaberiTermin5` | 9 | **9** | **49** | 27 | 44 | 22 |
| `OdaberiTermin6` | 7 | **7** | **55** | 16 | 28 | 15 |
| `OdaberiTermin7` | 3 | **3** | **61** | 15 | 18 | 10 |
| `ImaPristup` | 3 | **3** | **87** | 2 | 2 | 1 |
| `JeTutor` | 2 | **2** | **90** | 2 | 2 | 1 |
| `UcitajSlobodneTermineAsync` | 3 | **3** | **74** | 14 | 13 | 3 |
| `UcitajPredmetePoIdAsync` | 1 | **1** | **67** | 16 | 13 | 6 |
| `NapraviRjecnikNaziva` | 1 | **1** | **73** | 8 | 7 | 4 |
| `NazivPredmeta` | 2 | **2** | **90** | 2 | 5 | 1 |

![Code Metrics za refaktorisane metode](slike/code-metrics-refaktoring.png)

Alat za sve metode daje tačno iste vrijednosti kao ručni proračun. Konstante `PogledPristupOdbijen` i `NepoznatNazivPredmeta` imaju MI 93, CC 0 i Class Coupling 0.

**Ručni proračun po iteracijama:**

- **Iteracija 1** (`OdaberiTermin5`): dva složena `if` uslova (po 3 i 2 predikata) zamijenjena su s dva jednostavna `if`-a, a predikati su premješteni u `ImaPristup` (CC 3) i `JeTutor` (CC 2). Glavna metoda pada s 12 na 9.
- **Iteracija 2** (`OdaberiTermin6`): lambda s dva `&&` odlazi u `UcitajSlobodneTermineAsync` (CC 3), pa glavna metoda pada na 7.
- **Iteracija 3** (`OdaberiTermin7`): petlja, `if`, `?.` i `??` odlaze u pipeline i `NazivPredmeta` (CC 2), pa glavna metoda ostaje samo s dva `if` uslova i ima CC 3.

**Diskusija:**

- **Kompleksnost glavne metode pala je sa 12 na 3.** Svaka iteracija ju je smanjila: 12 → 9 (`OdaberiTermin5`) → 7 (`OdaberiTermin6`) → 3 (`OdaberiTermin7`). Sve izdvojene metode imaju CC najviše 3, dok je original imao 12 i bio u kategoriji umjereno složenih metoda. Za `OdaberiTermin7` dovoljna su 3 nezavisna puta, što je prema McCabeu najmanji broj testova za pokrivanje svih grana.
- **Maintainability Index glavne metode raste s svakom iteracijom:** 48 (tuning) → 49 → 55 → **61**. Konačna vrijednost je za 9 bodova veća od originala (52) i za 13 veća od tuning verzije (48), pa je refaktoring vratio ono što je tuning izgubio i premašio početno stanje. Prva iteracija (49) skoro ništa ne donosi jer metoda i dalje ima dugo tijelo; skok dolazi tek kad se izdvoje metode (iteracija 2) i petlja (iteracija 3).
- **Class Coupling glavne metode pao je sa 26 (original) i 28 (tuning) na 15.** Razlog je to što se rad s bazom (`DbContext`, `Termin`, `Predmet`, LINQ) preselio u `UcitajSlobodneTermineAsync` (14) i `UcitajPredmetePoIdAsync` (16). Glavna metoda sada samo koordinira pozive, pa zavisi od manjeg broja tipova.
- **Linije koda glavne metode:** 32 (original) i 47 (tuning) → 18, a izvršne linije 16 i 22 → 10. Metoda se može pročitati odjednom.
- **Pomoćne metode su kratke i jednostavne.** MI im je od 67 do 90, CC od 1 do 3. Najniži MI ima `UcitajPredmetePoIdAsync` (67), jer ima najveću spregu (16) zbog EF poziva, a najviši `JeTutor` i `NazivPredmeta` (90).
- **Ukupna kompleksnost nije pala.** Zbir CC svih sedam metoda iznosi 15 (3 + 3 + 2 + 3 + 1 + 1 + 2), a original je imao 12. Razlog je što svaka metoda ima osnovnu kompleksnost 1, a logika nije uklonjena, nego raspoređena. Poboljšanje je u raspodjeli: umjesto jedne metode s CC 12, imamo sedam metoda s CC najviše 3, od kojih se svaka može razumjeti i testirati zasebno.
- **Ukupan broj linija je porastao** (glavna metoda 18 plus pomoćne ukupno oko 40 linija, naspram 32 u originalu), jer svaka nova metoda ima svoj potpis i zagrade. To je cijena razdvajanja odgovornosti, a vidi se i da pojedinačne metode ostaju kratke.
- **Zaključak:** refaktoring je, za razliku od code tuninga, poboljšao sve metrike glavne metode (CC, MI, Class Coupling, broj linija), a brzina se nije promijenila (odjeljak 4.5), niti je promijenjeno ponašanje (odjeljak 4.4). Metrike i checklista se slažu: najveći skok MI-ja daje *Extract a routine* (iteracija 2) i *Substitute a simple algorithm* uz *Extract a routine* (iteracija 3), a *Replace a magic number* i *Move a complex boolean expression into a function* (iteracija 1) uglavnom smanjuju CC.
