# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Rasim Ćesko
* **Broj indeksa:** 19743
* **Tim / Grupa:** Grupa 1, Tim 2
* **Analizirana metoda:** `SystemManagerController.VerifikujTutora()` 


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

U slučaju da je kompleksnost odabrane metode manja od 7, potrebno je proširiti i obrazložiti na koji je način to urađeno. Metoda mora da se kompajlira. 

Metoda je imala dovoljnu kompleksnost, ali nije imala algoritam preračunavanja koji zahtijeva postavka. Proširena je brojanjem dodanih i preskočenih predmeta te računanjem procenta dodanih, koji se prikazuje u poruci o uspjehu.

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `fc151b9`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 12 | 13 | Alat po svemu sudeći broji i `&&` u lambda izrazima, a ne broji `??=` |
| **Broj linija koda (LOC)** | - | 77 (izvršnih 37) | - |
| **Indeks održavanja (MI)** | - | 42 | - |
| **Dubina nasljeđivanja / Coupling** | - | 3 (klasa) / 25 (metoda) | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 

  ![Kontrolni graf](dodatak_izvjestaju/rasim_cesko/cfg.jpg)
* **Screenshot IDE Code Metrics alata:**

  ![Code Metrics](dodatak_izvjestaju/rasim_cesko/metrike_baseline.png)
* **Raspisane putanje u kontrolnom grafu:** zbog petlje je broj svih putanja neograničen, pa je navedeno 12 linearno nezavisnih putanja (V(G) = 12).

| Putanja | Čvorovi | Uslov izvršavanja |
| :---: | :--- | :--- |
| P1 | 1-3-22 | `tutor == null` |
| P2 | 1-2-3-22 | korisnik nije tutor |
| P3 | 1-2-4-6-7-14-19-21-22 | JSON je `"[]"`, nema pojedinačnog predmeta |
| P4 | 1-2-4-5-6-7-14-19-21-22 | JSON je `null` |
| P5 | 1-2-4-6-14-19-21-22 | JSON je prazan string |
| P6 | 1-2-4-6-7-8-13-14-19-21-22 | JSON je `"null"`, pa je `ids == null` |
| P7 | 1-2-4-6-7-8-9-13-14-19-21-22 | JSON je `"[ ]"`, prazna lista |
| P8 | 1-2-4-6-7-8-9-10-11-9-13-14-19-20-21-22 | jedan novi predmet u listi |
| P9 | 1-2-4-6-7-8-9-10-12-9-13-14-19-20-21-22 | jedan već postojeći predmet u listi |
| P10 | 1-2-4-6-7-14-15-16-18-19-20-21-22 | novi pojedinačni predmet |
| P11 | 1-2-4-6-7-14-15-17-18-19-20-21-22 | postojeći pojedinačni predmet |
| P12 | 1-2-4-6-7-8-9-10-11-9-13-14-15-16-18-19-20-21-22 | novi predmet u listi i drugi novi pojedinačni |

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** Ciklomatska kompleksnost 13 i 77 linija koda pokazuju da metoda radi više poslova odjednom, pa za provjeru traži mnogo testnih slučajeva. Indeks održavanja 42 Visual Studio i dalje označava zelenim, ali je nizak u poređenju s ostalim metodama klase, što upućuje na teže razumijevanje i izmjene. Coupling 25 te ovisnost o `UserManager` i bazi otežavaju izolirano testiranje, a ponovljeni kod za dodavanje predmeta i upit u petlji su prvi kandidati za poboljšanje.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `d6b80a5`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

Svi testovi su u `UnitTestiranje-EarnLearn/Earn&Learn.Tests/VerifikujTutoraWhiteBoxTests.cs`. Prije svakog testa u komentaru je navedena white-box tehnika i specifičan slučaj.

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | Da | / | `P1_TutorNePostoji_VracaNotFound`, `P4_JsonNull_PostavljaSeNaPrazanNiz`, `P9_JedanPostojeciPredmetUListi_PreskacaGa`, `P11_PostojeciPojedinacniPredmet_PreskacaGa`, `P12_NoviPredmetUListiINoviPojedinacni_DodajeOba` |
| **Branch (Decision) coverage** | Da | / | `P1` – `P12` (svih 12 testova zajedno pokriva sve 32 grane grafa) |
| **Condition coverage** | Da | / | `P1`, `P2`, `P3`, `P5` te četiri `MCDC_*` testa za uslove u lambda izrazima |
| **MCDC coverage** | Da | / | `P1`, `P2`, `P3`, `P5`, `P8` (uslovi `\|\|` i `&&` u if-ovima) te `MCDC_ListaPredmetPostojiKodDrugogKorisnika_*`, `MCDC_ListaTutorImaDrugiPredmet_*`, `MCDC_PojedinacniPredmetPostojiKodDrugogKorisnika_*`, `MCDC_PojedinacniTutorImaDrugiPredmet_*` |
| **Loop coverage** | Da | / | 0 iteracija: `P7_JsonPraznaListaSaRazmakom_PetljaNulaIteracija`; 1 iteracija: `P8_JedanNoviPredmetUListi_DodajeGa`; više iteracija: `Loop_ViseIteracijaMijesano_DodajeNoveIPreskaceStare` |
| **Data flow coverage** | Da | / | `DataFlow_ProcenatSeCjelobrojnoZaokruzuje`, `P8`, `P9`, `P12`, `Loop_ViseIteracijaMijesano_*` (parovi def-use za `dodano`, `preskoceno`, `ukupno`, `procenat`, `poruka`) |
| **Path coverage** | Da (djelimično) | Svih putanja ima beskonačno mnogo zbog `foreach` petlje, pa je pokriven bazni skup od 12 linearno nezavisnih putanja (V(G) = 12) | `P1` – `P12` |

### 2.2. Dizajnirani testni slučajevi (Pregled)

U nazivima metoda izostavljen je prefiks `VerifikujTutora_`.

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `P1_TutorNePostoji_VracaNotFound` | `FindByIdAsync` vraća `null` | `NotFoundResult`, `UpdateAsync` se ne poziva | 1-3-22 |
| **TC-02** | `P2_KorisnikNijeTutor_VracaNotFound` | korisnik uloge Student | `NotFoundResult`, korisnik nije izmijenjen | 1-2-3-22 |
| **TC-03** | `P3_JsonPrazanNiz_VerifikujeBezDodavanja` | JSON `"[]"`, bez pojedinačnog predmeta | verifikovan, poruka bez statistike, 0 veza u bazi | 1-2-4-6-7-14-19-21-22 |
| **TC-04** | `P4_JsonNull_PostavljaSeNaPrazanNiz` | JSON `null` | JSON postaje `"[]"`, verifikovan, 0 veza | 1-2-4-5-6-7-14-19-21-22 |
| **TC-05** | `P5_JsonPrazanString_PreskacePetljuINeMijenjaJson` | JSON `""` | verifikovan, JSON ostaje `""`, 0 veza | 1-2-4-6-14-19-21-22 |
| **TC-06** | `P6_JsonTekstNull_IdsJeNullIResetujeJson` | JSON `"null"` | `ids == null`, JSON postaje `"[]"`, 0 veza | 1-2-4-6-7-8-13-14-19-21-22 |
| **TC-07** | `P7_JsonPraznaListaSaRazmakom_PetljaNulaIteracija` | JSON `"[ ]"` | petlja 0 puta, JSON `"[]"`, 0 veza | 1-2-4-6-7-8-9-13-14-19-21-22 |
| **TC-08** | `P8_JedanNoviPredmetUListi_DodajeGa` | JSON `"[1]"`, tutor nema predmet 1 | veza dodana, poruka `Dodano predmeta: 1 od 1 (100%).` | 1-2-4-6-7-8-9-10-11-9-13-14-19-20-21-22 |
| **TC-09** | `P9_JedanPostojeciPredmetUListi_PreskacaGa` | JSON `"[1]"`, tutor već ima predmet 1 | bez duplikata, poruka `0 od 1 (0%)` | 1-2-4-6-7-8-9-10-12-9-13-14-19-20-21-22 |
| **TC-10** | `P10_NoviPojedinacniPredmet_DodajeGaIBriseOznaku` | JSON `"[]"`, `PredmetNaCekanjaId = 5` | veza dodana, `PredmetNaCekanjaId == null`, `1 od 1 (100%)` | 1-2-4-6-7-14-15-16-18-19-20-21-22 |
| **TC-11** | `P11_PostojeciPojedinacniPredmet_PreskacaGa` | `PredmetNaCekanjaId = 5`, tutor već ima 5 | bez duplikata, oznaka obrisana, `0 od 1 (0%)` | 1-2-4-6-7-14-15-17-18-19-20-21-22 |
| **TC-12** | `P12_NoviPredmetUListiINoviPojedinacni_DodajeOba` | JSON `"[2]"`, `PredmetNaCekanjaId = 5` | 2 veze, `2 od 2 (100%)`, `UpdateAsync` jednom | 1-2-4-6-7-8-9-10-11-9-13-14-15-16-18-19-20-21-22 |
| **TC-13** | `Loop_ViseIteracijaMijesano_DodajeNoveIPreskaceStare` | JSON `"[1,2,3]"`, tutor ima 1 | 3 veze, `2 od 3 (66%)` | petlja 9-10-(11/12) više puta |
| **TC-14** | `DataFlow_ProcenatSeCjelobrojnoZaokruzuje` | JSON `"[1,2,3]"`, tutor ima 1 i 2 | `1 od 3 (33%)` (cjelobrojno dijeljenje) | 9-10-11, 9-10-12, 19-20 |
| **TC-15** | `MCDC_ListaPredmetPostojiKodDrugogKorisnika_DodajeSeZaTutora` | veza (`drugi`, 1), JSON `"[1]"` | predmet se dodaje tutoru (lambda: A=F, B=T) | 10 → 11 |
| **TC-16** | `MCDC_ListaTutorImaDrugiPredmet_DodajeSeTrazeni` | veza (`t1`, 2), JSON `"[1]"` | predmet 1 se dodaje (lambda: A=T, B=F) | 10 → 11 |
| **TC-17** | `MCDC_PojedinacniPredmetPostojiKodDrugogKorisnika_DodajeSeZaTutora` | veza (`drugi`, 5), `PredmetNaCekanjaId = 5` | predmet se dodaje tutoru (lambda: A=F, B=T) | 15 → 16 |
| **TC-18** | `MCDC_PojedinacniTutorImaDrugiPredmet_DodajeSeTrazeni` | veza (`t1`, 6), `PredmetNaCekanjaId = 5` | predmet 5 se dodaje (lambda: A=T, B=F) | 15 → 16 |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**

  ![Test Runner](dodatak_izvjestaju/rasim_cesko/test_runner.png)

  ![Code Coverage](dodatak_izvjestaju/rasim_cesko/code_coverage.png)

  Svih 18 testova iz `VerifikujTutoraWhiteBoxTests` prolazi (ukupno 810 testova u projektu, 0 neuspjelih). Code Coverage pokrenut samo nad ovom klasom pokazuje 100% pokrivenost linija metode `VerifikujTutora`.

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `Stopwatch.GetTimestamp()` za vrijeme i `GC.GetTotalAllocatedBytes(precise: true)` za alociranu memoriju, u Release konfiguraciji. Test `VerifikujTutoraTuningTests.Benchmark_VerifikujTutora_VrijemeIMemorija`: 300 mjerenja uz 30 zagrijavanja, scenarij s 200 predmeta u listi (tutor već ima 100), 500 veza drugih korisnika u bazi i jedan pojedinačni predmet. Priprema baze nije uključena u mjerenje, a verzije se izvršavaju naizmjenično u svakoj iteraciji. Ispravnost tuninga provjerava test `Tuning_SveVerzijeDajuIdenticanRezultatKaoOriginal` (15 scenarija, sve verzije daju isti rezultat kao original).

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

Vrijeme je srednja vrijednost (u zagradi medijan). Metode su `VerifikujTutora`, `VerifikujTutora1`, `VerifikujTutora2` i `VerifikujTutora3`.

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `d6b80a5` | Početno stanje metode (`AnyAsync` upit za svaki predmet u petlji) | 23.750 ms (18.439) | 8108.7 KB | 13 | 42 |
| **1. Eliminacija upita u petlji (HashSet)** | `15c7ac2` | Postojeći predmeti tutora učitavaju se jednim upitom u `HashSet`, a u petlji se koristi `Contains`. | 1.189 ms (0.650) | 364.4 KB | 11 | 44 |
| **2. Projekcija i AsNoTracking** | `59eb063` | Učitava se samo kolona `idPredmeta` bez praćenja entiteta u change trackeru. | 0.922 ms (0.521) | 281.1 KB | 11 | 44 |
| **3. AddRange i lokalne varijable** | `a099ad5` | Invarijante petlje izdvojene u lokalne varijable, a nove veze dodaju se jednim `AddRange`. | 0.861 ms (0.548) | 280.2 KB | 12 | 42 |

* **Screenshot rezultata mjerenja:**

  ![Rezultati mjerenja](dodatak_izvjestaju/rasim_cesko/benchmark_rezultati.png)
* **Screenshot Code Metrics nakon tuninga (sve četiri verzije):**

  ![Code Metrics nakon tuninga](dodatak_izvjestaju/rasim_cesko/metrike_tuning.png)
* **Screenshot testova (uključujući test pariteta):**

  ![Test Runner nakon tuninga](dodatak_izvjestaju/rasim_cesko/test_runner_tuning.png)

Napomena: mjerenje je rađeno nad EF Core InMemory providerom, pa su apsolutna vremena manja nego nad stvarnom bazom, gdje bi svaki upit u petlji bio skuplji i dobitak tehnike 1 još veći.

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `6d2fab8`
 **Kratka analiza (maksimalno 4 rečenice):** Tehnika 1 uklanja 200 upita u petlji i ubrzava metodu oko 20 puta (23.75 na 1.19 ms) uz oko 22 puta manju alokaciju (8109 na 364 KB), a V(G) pada s 13 na 11 jer nestaju dva `&&` iz lambdi, pa MI raste s 42 na 44. Tehnika 2 daje dodatnih oko 23% manje vremena i memorije (0.92 ms, 281 KB) uz nepromijenjene V(G) i MI, jer mijenja samo upit u pomoćnoj metodi. Tehnika 3 nema mjerljiv efekat (srednje vrijeme 0.861 naspram 0.922 ms, ali medijan 0.548 naspram 0.521 ms, memorija 280.2 naspram 281.1 KB, što je u okviru šuma), a dodatni `if (noveVeze.Count > 0)` diže V(G) na 12 i spušta MI na 42. Najveći dobitak dolazi od algoritamske promjene (N+1 upiti), dok mikro-optimizacije koštaju čitljivosti, što se ispravlja u refaktoringu.

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `7d687ff`

Refaktoring je urađen nad finalnom verzijom iz tuninga (`VerifikujTutora3`) u novu metodu `VerifikujTutora4`, a stare verzije su ostavljene netaknute radi poređenja. Prije refaktoringa je stanje commitovano (`3ca0f04`), a stare verzije su ostavljene netaknute kao tačka povratka; a regresija je provjerena (slajd "Refactoring Safely": retest) testom pariteta `Tuning_SveVerzijeDajuIdenticanRezultatKaoOriginal`, proširenim na `VerifikujTutora4` (15 scenarija). Svih 812 testova prolazi.

### 4.1. Pregled refaktoring koraka po checklisti

Stavke su numerisane redoslijedom kojim se pojavljuju u checklisti "Summary of Refactorings" iz Predavanja 8-1 (slajdovi 17–24), posebno za svaki nivo.

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Replace a magic number with a named constant | Data Level, stavka 1 | Broj `100` zamijenjen konstantom `PunProcenat`, a literal `"[]"` konstantom `PrazanJsonNiz`. |
| **2.** | Rename a variable with a clearer or more informative name | Data Level, stavka 2 | `ids` je postao `predmetiNaCekanju`, a `predmetId` je postao `idPredmeta`. |
| **3.** | Replace an expression with a routine | Data Level, stavka 4 | Duplirani blok "dodaj ili preskoči" iz liste i iz pojedinačnog predmeta sveden na jednu metodu `DodajAkoNePostoji`. |
| **4.** | Move a complex boolean expression into a well-named boolean function | Statement Level, stavka 2 | Uslovi izdvojeni u `JeTutor(...)` i `ImaListuPredmetaNaCekanju(...)`. |
| **5.** | Return as soon as you know the answer instead of assigning a return value within nested if-then-else statements | Statement Level, stavka 5 | Ugniježđeni `if` blokovi i `else` grane zamijenjeni ranim izlazom: guard klauzule `return` u `ObradiListuPredmetaNaCekanju` i `ObradiPojedinacniPredmetNaCekanju` te `return` umjesto `else` u `DodajAkoNePostoji`. |
| **6.** | Extract a routine | Routine Level, stavka 1 | Izdvojene `ObradiListuPredmetaNaCekanju`, `ObradiPojedinacniPredmetNaCekanju` i `NapraviPorukuUspjeha`. |
| **7.** | Convert a long routine to a class | Routine Level, stavka 3 | Stanje i pravilo dodavanja (`Dodano`, `Preskoceno`, `NoveVeze`, `DodajAkoNePostoji`) prešli u privatnu klasu `ObradaPredmeta`. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 12 | 2 | -10 |
| **Broj linija koda (LOC)** | 82 | 21 | -61 |
| **Indeks održavanja (MI)** | 42 | 57 | +15 |

Metrike novih članova: `JeTutor` MI 89 / V(G) 2, `ImaListuPredmetaNaCekanju` MI 90 / 2, `ObradiListuPredmetaNaCekanju` MI 72 / 4, `ObradiPojedinacniPredmetNaCekanju` MI 76 / 2, `NapraviPorukuUspjeha` MI 71 / 2, `DodajAkoNePostoji` MI 70 / 2. Klasa `ObradaPredmeta` ima MI 85, V(G) 10 (zbir svih njenih članova).

Performanse nakon refaktoringa (isto mjerenje: 300 iteracija, 30 zagrijavanja, 200 predmeta; benchmark je pokrenut ponovo, pa se apsolutni brojevi malo razlikuju od tabele u sekciji 3.1, što je šum mjerenja):

| Verzija | Srednje vrijeme (ms) | Medijan (ms) | Alocirana memorija (KB) |
| :--- | :---: | :---: | :---: |
| 3. `VerifikujTutora3` | 0.831 | 0.595 | 279.6 |
| 4. `VerifikujTutora4` (refaktoring) | 0.970 | 0.553 | 279.3 |

 **Screenshot finalnog stanja Code Metrics alata:**

  ![Code Metrics nakon refaktoringa](dodatak_izvjestaju/rasim_cesko/metrike_refaktoring.png)

  ![Code Metrics nakon refaktoringa – klasa ObradaPredmeta](dodatak_izvjestaju/rasim_cesko/metrike_refaktoring_2.png)

  ![Benchmark nakon refaktoringa](dodatak_izvjestaju/rasim_cesko/benchmark_refaktoring.png)

  ![Test Runner nakon refaktoringa](dodatak_izvjestaju/rasim_cesko/test_runner_refaktoring.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** Glavna metoda sada samo orkestrira pozive helpera (V(G) 12 → 2, LOC 82 → 21, MI 42 → 57), pa se čita kao opis toka, a svaki helper ima V(G) najviše 4 i može se testirati zasebno. Kompleksnost nije nestala nego je raspoređena po helperima i klasi `ObradaPredmeta`, pa je zbir V(G) svih dijelova veći nego prije (24 naspram 12), ali je svaki dio jednostavan i ima visok MI (70–90). Performanse su ostale iste (memorija 279.3 naspram 279.6 KB, medijan 0.553 naspram 0.595 ms, a razlika u srednjem vremenu je u okviru šuma), što uz zeleni test pariteta potvrđuje da refaktoring nije promijenio ponašanje.
