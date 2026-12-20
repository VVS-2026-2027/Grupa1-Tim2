# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Hana Hodžić
* **Broj indeksa:** 19720
* **Tim / Grupa:** Grupa 1, Tim 2
* **Analizirana metoda:** `TutorController.Dashboard()` (`UnitTestiranje-EarnLearn/Earn&Learn/Controllers/TutorController.cs`)

---

## 0. Proširenje metode

Metoda nije proširivana. Ručno određena ciklomatska kompleksnost je 9 (minimum je 7), a metoda već sadrži `if` iskaze, petlju (`foreach` nad terminima) i algoritam preračunavanja (zarada tutora po mjesecima, za tekući mjesec i za tekuću godinu).

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `3036170`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Code Metrics | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 9 | 18 | Alat dodatno broji 4 operatora `??`, 1 operator `?.` i 4 operatora `&&` u LINQ upitima: 9 + 4 + 1 + 4 = 18 |
| **Broj linija koda (LOC)** | - | 79 (izvršnih 33) | - |
| **Indeks održavanja (MI)** | - | 41 | - |
| **Dubina nasljeđivanja / Coupling** | - | 3 (klasa) / 32 (metoda) | - |

Ručni proračun, na tri načina:

* **Metoda binarnih odluka:** V(G) = P + 1 = 8 + 1 = 9. Odluke su: `user == null`, `user.Uloga != Uloga.Tutor` (drugi dio uslova `||`), `VerifikovanTutor != true`, `foreach`, tri ternarna operatora `?:` u petlji i `if (user.Uloga == Uloga.Tutor)`.
* **Formula:** V(G) = E − N + 2 = 29 − 22 + 2 = 9.
* **Regioni:** 8 zatvorenih oblasti grafa + 1 vanjska = 9.

### 1.2. Kontrolni graf i Code Metrics

* **Rukom nacrtan kontrolni graf (CFG):** rombovi su odluke, krugovi su naredbe, T = tačno, F = netačno. Grana 19 → 21 postoji u kodu, ali nije izvodiva (vidi putanju P9).

  ![Kontrolni graf](dodatak_izvjestaju/HanaHodzic/cfg.jpg)

* **Značenje čvorova** (linije se odnose na `TutorController.cs`):

| Čvor | Vrsta | Značenje | Linije |
| :---: | :--- | :--- | :---: |
| 1 | odluka | `user == null` (prije toga se učita prijavljeni korisnik) | 28–29 |
| 2 | odluka | `user.Uloga != Uloga.Tutor` | 29 |
| 3 | naredba | `return RedirectToAction("Index", "Home")` | 30 |
| 4 | odluka | `user.VerifikovanTutor != true` | 32 |
| 5 | naredba | `return View("VerifikacijaNaCekanju")` | 33 |
| 6 | naredba | učitavanje najviše 10 nadolazećih termina | 35–41 |
| 7 | odluka | `foreach`: ima li još termina | 42 |
| 8 | odluka | `t.idPredmeta.HasValue` | 44 |
| 9 | naredba | učitavanje predmeta iz baze | 45 |
| 10 | naredba | `predmet = null` | 46 |
| 11 | odluka | `!string.IsNullOrEmpty(t.idStudenta)` | 48 |
| 12 | naredba | učitavanje studenta iz baze | 49 |
| 13 | naredba | `student = null` | 50 |
| 14 | odluka | `student != null` | 56 |
| 15 | naredba | `ImeStudenta` = ime i prezime | 56 |
| 16 | naredba | `ImeStudenta = null` | 56 |
| 17 | naredba | dodavanje termina u listu | 52–57 |
| 18 | naredba | računanje zarade po mjesecima | 60–81 |
| 19 | odluka | `user.Uloga == Uloga.Tutor` (uvijek tačno) | 83 |
| 20 | naredba | upis cijene i prosječne ocjene u `ViewBag` | 85–86 |
| 21 | naredba | učitavanje `sviPredmeti`, pravljenje modela i `return View(model)` | 89–102 |
| 22 | kraj | izlaz iz metode | 103 |

* **Screenshot Code Metrics alata (sve verzije metode):**

  ![Code Metrics](dodatak_izvjestaju/HanaHodzic/code_metrics.png)

  Početno stanje je red `Dashboard()`.

* **Raspisane putanje:** bazni skup od V(G) = 9 linearno nezavisnih putanja.

| Putanja | Čvorovi | Uslov izvršavanja |
| :---: | :--- | :--- |
| P1 | 1-3-22 | korisnik nije prijavljen |
| P2 | 1-2-3-22 | korisnik nije tutor |
| P3 | 1-2-4-5-22 | tutor nije verifikovan |
| P4 | 1-2-4-6-7-18-19-20-21-22 | tutor nema nadolazećih termina |
| P5 | 1-2-4-6-7-8-9-11-12-14-15-17-7-18-19-20-21-22 | termin ima predmet i studenta |
| P6 | 1-2-4-6-7-8-10-11-12-14-15-17-7-18-19-20-21-22 | termin nema predmet, ima studenta |
| P7 | 1-2-4-6-7-8-9-11-13-14-16-17-7-18-19-20-21-22 | termin ima predmet, nema studenta |
| P8 | 1-2-4-6-7-8-9-11-12-14-16-17-7-18-19-20-21-22 | id studenta je upisan, ali student ne postoji u bazi |
| P9 | 1-2-4-6-7-18-19-21-22 | **neizvodiva:** metoda do čvora 19 dolazi samo ako je korisnik tutor (čvor 2) |

### 1.3. Diskusija kvaliteta koda

**Kratka analiza (maksimalno 3 rečenice):** Ručni V(G) = 9 je na gornjoj granici umjerene vrijednosti (preporuka je manje od 10), a vrijednost 18 iz alata, koja broji i skrivene uslove, spada u opseg 10–20 u kojem se preporučuje podjela modula. MI = 41 je u zelenom opsegu Visual Studija (20–100), ali 79 linija i coupling 32 pokazuju da metoda radi više poslova: provjerava pristup, učitava termine, računa zaradu i priprema prikaz. Analiza je otkrila i dva konkretna problema: uslov koji je uvijek tačan (čvor 19) i upit `sviPredmeti` čiji se rezultat nigdje ne koristi.

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `442e435`

Svi testovi su u `UnitTestiranje-EarnLearn/Earn&Learn.Tests/TutorDashboardWhiteBoxTests.cs`. Prije svakog testa u komentaru su navedeni tehnika i slučaj. U nazivima ispod je izostavljen prefiks `Dashboard_`.

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | Da | Izvršene su sve linije metode (61/61). | `P1`, `P3`, `P5` (zajedno izvršavaju oba rana izlaza i glavni tok) i ostali |
| **Branch (Decision) coverage** | Da | Pokrivene su sve izvodive grane, 28 od 29; grana 19 → 21 nije izvodiva. | `P1` – `P8` |
| **Condition coverage** | Da | Svaki pojedinačni uslov u složenim izrazima je bio i tačan i netačan. | `P1`, `P2`, `P4`, `Mcdc_FilterTermina`, `Mcdc_FilterTransakcija` |
| **MCDC coverage** | Da | Uslov `\|\|` (n = 2): 3 testa; filter termina (n = 2): 3 slučaja; filter transakcija (n = 4): 5 slučajeva. | `P1`, `P2`, `P4`, `Mcdc_FilterTermina`, `Mcdc_FilterTransakcija` |
| **Loop coverage** | Da | Zbog `Take(10)` je n = 10, pa su testirani 0, 1, 2, 5, 9, 10 i 11 termina. | `Loop_BrojProlaza` |
| **Data flow coverage** | Da | Praćene su varijable `transakcijeGodina`, `zaradaPoMjesecima`, `zaradaOvajMjesec`, `zaradaOvaGodina` i polja korisnika. Uočena je anomalija: `sviPredmeti` je definisana, a nikad korištena. | `DataFlow_ZaradaOdTransakcijaDoPrikaza`, `DataFlow_PodaciTutoraStizuDoModela`, `DataFlow_NedefinisanaPoljaPostajuNula` |
| **Path coverage** | Da (bazni skup) | Potpuna pokrivenost nije praktična: jedan prolaz petlje ima 6 izvodivih varijanti, pa za 0–10 prolaza postoji 72.559.414 izvodivih putanja. Zato je testiran bazni skup. | `P1` – `P8` |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `P1_KorisnikNijePrijavljen_PreusmjeravaNaPocetnu` | korisnik je `null` | preusmjeravanje na `Home/Index` | P1 |
| **TC-02** | `P2_KorisnikNijeTutor_PreusmjeravaNaPocetnu` | korisnik je student | preusmjeravanje na `Home/Index` | P2 |
| **TC-03** | `P3_TutorNijeVerifikovan_VracaPogledZaCekanje` | `VerifikovanTutor` = `false`, `null` | pogled `VerifikacijaNaCekanju` | P3 |
| **TC-04** | `P4_BezTermina_VracaPraznuListu` | verifikovan tutor, prazna baza | model sa praznom listom | P4 |
| **TC-05** | `P5_TerminSaPredmetomIStudentom_PopunjavaObaNaziva` | termin sa predmetom i studentom | „Matematika“, „Lejla Begić“ | P5 |
| **TC-06** | `P6_TerminBezPredmeta_ImePredmetaJeNull` | termin bez predmeta | `ImePredmeta` je `null` | P6 |
| **TC-07** | `P7_TerminBezStudenta_ImeStudentaJeNull` | slobodan termin | `ImeStudenta` je `null` | P7 |
| **TC-08** | `P8_StudentObrisanIzBaze_ImeStudentaJeNull` | id studenta kojeg nema u bazi | `ImeStudenta` je `null`, bez izuzetka | P8 |
| **TC-09** | `Mcdc_FilterTermina` | TT, FT, TF | 1, 0, 0 termina | upit u čvoru 6 |
| **TC-10** | `Mcdc_FilterTransakcija` | TTTT, FTTT, TFTT, TTFT, TTTF | zarada 50, 0, 0, 0, 0 | upit u čvoru 18 |
| **TC-11** | `Loop_BrojProlaza` | 0, 1, 2, 5, 9, 10, 11 termina | 0, 1, 2, 5, 9, 10, 10 termina, sortirano po datumu | petlja 7 → … → 17 → 7 |
| **TC-12** | `DataFlow_ZaradaOdTransakcijaDoPrikaza` | 10 + 20,5 u tekućem i 100 u drugom mjesecu | mjesec 30,5; godina 130,5 | čvor 18 |
| **TC-13** | `DataFlow_PodaciTutoraStizuDoModela` | popunjena polja tutora | iste vrijednosti u modelu i `ViewBag` | čvorovi 20, 21 |
| **TC-14** | `DataFlow_NedefinisanaPoljaPostajuNula` | polja tutora su `null` | vrijednosti su 0 | čvorovi 20, 21 |

### 2.3. Dokaz izvršavanja i pokrivenosti

* **Screenshot Test Runner-a:**

  ![Test Runner](dodatak_izvjestaju/HanaHodzic/test_runner.png)

* **Screenshot Code Coverage alata** (označen je red metode `Dashboard`; ostale metode ovi testovi ne pozivaju):

  ![Code Coverage](dodatak_izvjestaju/HanaHodzic/code_coverage.png)

* **Ispis Test Runner-a i Code Coverage alata:** [testovi_i_pokrivenost.txt](dodatak_izvjestaju/HanaHodzic/testovi_i_pokrivenost.txt)

Svih 14 test metoda (27 slučajeva) prolazi, a pokrivenost metode je 61/61 linija. Alat prijavljuje i 100% grana, iako grana 19 → 21 nikad nije izvršena: do linije iza tog `if` iskaza dolazi se i kroz tačnu granu, pa je alat najvjerovatnije računa kao pokrivenu. Zato je pokrivenost grana provjerena i ručno, preko grafa.

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** `Stopwatch` za vrijeme i `GC.GetTotalAllocatedBytes` za alociranu memoriju, u Release konfiguraciji. Mjerenje je u testu `Benchmark_Dashboard_VrijemeIMemorija` (`TutorDashboardTuningTests.cs`): 1000 pokretanja svake verzije nakon 100 zagrijavanja, verzije se izvršavaju naizmjenično, a baza je SQLite (kao u aplikaciji) sa 10 termina, 107 predmeta i 2000 transakcija.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

Svaka verzija uključuje i sve prethodne izmjene.

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme, prosjek (medijan) | Alocirana memorija | SQL upita | McCabe ($V(G)$) | MI |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: | :---: |
| **0. Baseline** `Dashboard` | `3036170` | Početno stanje metode. | 6,148 ms (5,815) | 1494,2 KB | 23 | 18 | 41 |
| **1. Uklanjanje nepotrebnog posla** `Dashboard1` | `9e7b7c0` | Uklonjeni upit `sviPredmeti`, čiji se rezultat ne koristi, i provjera uloge koja je uvijek tačna. | 5,983 ms (5,526) | 1412,1 KB | 22 | 17 | 42 |
| **2. Spajanje petlji** `Dashboard2` | `8971907` | 12 prolaza kroz transakcije (po jedan za svaki mjesec) zamijenjeno je jednim. | 5,712 ms (5,312) | 1410,6 KB | 22 | 18 | 43 |
| **3. Izmještanje upita iz petlje** `Dashboard3` | `531bfc9` | Predmeti i studenti se učitavaju prije petlje, po jednim upitom, a petlja ih traži u rječniku. | 4,902 ms (4,542) | 1235,2 KB | 4 | 18 | 39 |
| **4. Manje podataka iz baze** `Dashboard4` | `19bb20e` | Čitaju se samo potrebne kolone (projekcija), a termini bez praćenja izmjena (`AsNoTracking`). | 2,536 ms (2,189) | 521,0 KB | 4 | 18 | 38 |

* **Screenshot Code Metrics nakon tuninga** (redovi `Dashboard()` do `Dashboard4()`):

  ![Code Metrics](dodatak_izvjestaju/HanaHodzic/code_metrics.png)

* **Screenshot rezultata mjerenja** (uključuje i verziju nakon refaktoringa):

  ![Rezultati mjerenja](dodatak_izvjestaju/HanaHodzic/benchmark.png)

Test `SveVerzije_VracajuIstiRezultatKaoOriginal` u 12 scenarija potvrđuje da sve verzije vraćaju isti rezultat kao original.

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** `fbdf300`

**Kratka analiza (maksimalno 4 rečenice):** Ukupno je vrijeme smanjeno za 59% (6,148 na 2,536 ms), memorija za 65% (1494,2 na 521,0 KB), a broj SQL upita sa 23 na 4. Najviše su donijele tehnika 4 (vrijeme −48%, memorija −58% u odnosu na tehniku 3) i tehnika 3 (vrijeme −14%), dok su tehnike 1 i 2 smanjile prosječno vrijeme za samo 3%, odnosno 5%, što je blizu šuma mjerenja, jer računanje u memoriji traje zanemarivo kratko u odnosu na rad s bazom. V(G) se gotovo nije promijenio (18 → 17 → 18), a MI je pao sa 41 na 38 jer je za brži kod bilo potrebno više linija. Zaključak je da bolje performanse ne znače i lakše održavanje, pa je nakon tuninga potreban refaktoring.

---

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `7d6b757`

Refaktoring polazi od `Dashboard4` i urađen je u metodi `Dashboard5`. Nakon svakog koraka pokrenut je test jednakosti sa originalom i napravljen je commit.

### 4.1. Pregled refaktoring koraka po checklisti

Metrike se odnose na glavnu metodu `Dashboard5` nakon datog koraka (polazno: V(G) 18, MI 38).

| Redni br. | Stavka iz checkliste (Predavanje 8-1) | Nivo | Kratki opis promjene u kodu | V(G) | MI | Commit |
| :---: | :--- | :--- | :--- | :---: | :---: | :---: |
| **1.** | Replace a magic number with a named constant | Data Level | Brojevi 10 i 12 su konstante `MaksNadolazecihTermina` i `BrojMjeseci`. | 18 | 38 | `4811fce` |
| **2.** | Move a complex boolean expression into a well-named boolean function | Statement Level | Uslov `user == null \|\| user.Uloga != Uloga.Tutor` je metoda `JeTutor`. | 17 | 39 | `9d694b5` |
| **3.** | Extract a routine | Routine Level | Zarada se računa u metodi `UcitajZaraduPoMjesecima`. | 13 | 41 | `9a2d35d` |
| **4.** | Extract a routine | Routine Level | Termini se učitavaju u metodi `UcitajNadolazeceTermine`. | 7 | 51 | `02e2e8c` |
| **5.** | Substitute a simple algorithm for a complex algorithm | Routine Level | Petlja sa tri ternarna operatora zamijenjena je sa `Select` i rječnicima naziva; pomoćna metoda iz koraka 4 ima V(G) 7 → 3 i MI 49 → 63. | 7 | 51 | `7fbf1d2` |
| **6.** | Rename a variable with a clearer or more informative name; Introduce an intermediate variable | Data Level | `user` je postao `tutor`, `nadolazaciDetalji` je postao `nadolazaciTermini`, a trenutno vrijeme je u varijabli `sada`. | 7 | 53 | `7d6b757` |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (`Dashboard4`) | Poslije Refaktoringa (`Dashboard5`) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 18 | 7 | −11 |
| **Broj linija koda (LOC)** | 87 (izvršnih 41) | 35 (izvršnih 15) | −52 (−26) |
| **Indeks održavanja (MI)** | 38 | 53 | +15 |
| **Class Coupling** | 34 | 17 | −17 |

Metrike novih metoda (V(G) / MI): `JeTutor` 2 / 90, `UcitajZaraduPoMjesecima` 5 / 65, `UcitajNadolazeceTermine` 3 / 63, `UcitajNazivePredmeta` 1 / 66, `UcitajImenaStudenata` 1 / 65.

* **Screenshot Code Metrics nakon refaktoringa** (red `Dashboard5()` i metode ispod njega):

  ![Code Metrics](dodatak_izvjestaju/HanaHodzic/code_metrics.png)

* **Screenshot Test Runner-a nakon refaktoringa** (svi testovi u projektu):

  ![Test Runner nakon refaktoringa](dodatak_izvjestaju/HanaHodzic/test_runner_refaktoring.png)

### 4.3. Zaključak o refaktoringu

**Kratka analiza (maksimalno 3 rečenice):** Glavna metoda je pala sa V(G) 18 na 7, a MI je porastao sa 38 na 53, pa se sada čita kao kratak opis toka, a svaka pomoćna metoda ima jedan zadatak i V(G) najviše 5. Kompleksnost nije nestala nego je raspoređena: zbir V(G) svih dijelova je 19, ali se svaki dio može razumjeti i mijenjati zasebno. Performanse su ostale iste kao poslije tuninga (2,437 naspram 2,536 ms, a memorija je u obje verzije 521,0 KB), a svih 821 testova u projektu prolazi.
