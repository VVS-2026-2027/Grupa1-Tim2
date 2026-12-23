# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Mehmed Šišić
* **Broj indeksa:** 19738
* **Tim / Grupa:** Grupa1-Tim2
* **Analizirana metoda:** `StudentController.OdaberiTermin()` 


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

U slučaju da je kompleksnost odabrane metode manja od 7, potrebno je proširiti i obrazložiti na koji je način to urađeno. Metoda mora da se kompajlira. 

Metoda je proširena izračunom cijene svakog termina: vikend doplata (+20 %), popust za online termine (−10 %) i last-minute popust za termine unutar 24 sata (−15 %). Originalna metoda nije sadržavala algoritam preračunavanja, koji zadatak traži. Proširenjem su dodana tri `if` iskaza i jedan složeni uslov, pa ručno izračunata kompleksnost raste sa 9 na 13.

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `9d8f78b`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 13 | 16 | Alat dodatno broji dva `&&` u `Where` lambda izrazu i `?.` odvojeno od `??`. |
| **Broj linija koda (LOC)** | - | 48 | - |
| **Indeks održavanja (MI)** | - | 46 | - |
| **Dubina nasljeđivanja / Coupling** | - | - / 29 | Dubina nasljeđivanja se ne prikazuje na nivou metode. |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 
  ![Kontrolni graf](dodatak_izvjestaju/mehmed_sisic/cfg.jpg)
* **Screenshot IDE Code Metrics alata:**
  ![Code Metrics baseline](dodatak_izvjestaju/mehmed_sisic/code_metrics_baseline.png)
* **Čvorovi kontrolnog grafa:**

| Čvor | Sadržaj | Prelazi |
| :---: | :--- | :--- |
| 1 | `student == null` | T→4, F→2 |
| 2 | `student.Uloga != Uloga.Student` | T→3, F→5 |
| 3 | `student.Uloga != Uloga.Tutor` | T→4, F→5 |
| 4 | `return View("PristupOdbijen")` | →23 |
| 5 | dohvat tutora, `tutor == null` | T→7, F→6 |
| 6 | `tutor.Uloga != Uloga.Tutor` | T→7, F→8 |
| 7 | `return NotFound()` | →23 |
| 8 | dohvat termina, kreiranje rječnika | →9 |
| 9 | `foreach`: ima li sljedeći termin | T→10, F→22 |
| 10 | `t.idPredmeta.HasValue` | T→11, F→14 |
| 11 | dohvat predmeta, `p?.naziv` postoji | T→12, F→13 |
| 12 | upis naziva predmeta | →14 |
| 13 | upis „—“ | →14 |
| 14 | početna cijena, `dan == Saturday` | T→16, F→15 |
| 15 | `dan == Sunday` | T→16, F→17 |
| 16 | `cijena *= 1.20` | →17 |
| 17 | termin je online | T→18, F→19 |
| 18 | `cijena *= 0.90` | →19 |
| 19 | termin je unutar 24 sata | T→20, F→21 |
| 20 | `cijena *= 0.85` | →21 |
| 21 | upis zaokružene cijene | →9 |
| 22 | `ViewBag`, `return View(termini)` | →23 |
| 23 | kraj |  |

* **Raspisane putanje u kontrolnom grafu:** zbog petlje je broj svih mogućih putanja neograničen, pa su navedene nezavisne (bazne) putanje.

| Putanja | Čvorovi | Slučaj |
| :---: | :--- | :--- |
| P1 | 1-4-23 | korisnik nije prijavljen |
| P2 | 1-2-3-4-23 | uloga nije ni Student ni Tutor |
| P3 | 1-2-5-7-23 | student, tutor ne postoji |
| P4 | 1-2-3-5-7-23 | prijavljen je tutor, traženi tutor ne postoji |
| P5 | 1-2-5-6-7-23 | traženi korisnik nije tutor |
| P6 | 1-2-5-6-8-9-22-23 | nema slobodnih termina |
| P7 | 1-2-5-6-8-9-10-14-15-17-19-21-9-22-23 | termin bez predmeta, radni dan, nije online, za više od 24 h |
| P8 | 1-2-5-6-8-9-10-11-12-14-15-17-19-21-9-22-23 | predmet postoji |
| P9 | 1-2-5-6-8-9-10-11-13-14-15-17-19-21-9-22-23 | predmet nije pronađen |
| P10 | 1-2-5-6-8-9-10-14-16-17-19-21-9-22-23 | subota |
| P11 | 1-2-5-6-8-9-10-14-15-16-17-19-21-9-22-23 | nedjelja |
| P12 | 1-2-5-6-8-9-10-14-15-17-18-19-21-9-22-23 | online termin |
| P13 | 1-2-5-6-8-9-10-14-15-17-19-20-21-9-22-23 | termin unutar 24 h |

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** Ciklomatska kompleksnost 16 pokazuje da metoda ima mnogo grananja i da za temeljito testiranje treba veći broj testnih slučajeva. Indeks održavanja 46 je u zelenoj zoni alata (20–100), ali metoda istovremeno radi autorizaciju, dohvat podataka i izračun cijene, što otežava održavanje. Coupling od 29 ukazuje na zavisnost od velikog broja tipova, pa su za testiranje potrebni mock objekti i testna baza.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `182c596`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | / | `Statement_SveNaredbePetlje_RacunaCijenu`, `Statement_Vikend_DodajeDoplatu` |
| **Branch (Decision) coverage** | Da | / | `Branch_NijePrijavljen_…`, `Branch_TutorNePostoji_…`, `Branch_BezPopustaIDoplate_…` (uz Statement testove) |
| **Condition coverage** | Da | / | 7 metoda `Condition_…` |
| **MCDC coverage** | Da | / | `Mcdc_ProvjeraPristupa`, `Mcdc_ProvjeraTutora`, `Mcdc_Vikend` |
| **Loop coverage** | Da | / | `Loop_RazlicitBrojTermina` (0, 1, 2, 10) |
| **Data flow coverage** | Da | / | 4 metode `DataFlow_…` |
| **Path coverage** | Da | Zbog petlje je broj svih putanja neograničen, pa se testiraju bazne putanje. | `Path_P6_…`, `Path_P8_…` (ostale bazne putanje pokrivaju testovi iz tabele 2.2) |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `Branch_NijePrijavljen_PristupOdbijen` | korisnik `null` | PristupOdbijen | P1: 1-4-23 |
| **TC-02** | `Condition_SystemManager_PristupOdbijen` | uloga SystemManager | PristupOdbijen | P2: 1-2-3-4-23 |
| **TC-03** | `Branch_TutorNePostoji_NotFound` | Student, id „nema“ | NotFound | P3: 1-2-5-7-23 |
| **TC-04** | `Condition_Tutor_ProlaziProvjeru` | Tutor, id „nema“ | NotFound | P4: 1-2-3-5-7-23 |
| **TC-05** | `Condition_TrazeniNijeTutor_NotFound` | id studenta „s2“ | NotFound | P5: 1-2-5-6-7-23 |
| **TC-06** | `Path_P6_NemaTermina` | tutor bez termina | prazna lista | P6: 1-2-5-6-8-9-22-23 |
| **TC-07** | `Branch_BezPopustaIDoplate_OsnovnaCijena` | srijeda, uživo, 100 KM | 100 | P7: 1-2-5-6-8-9-10-14-15-17-19-21-9-22-23 |
| **TC-08** | `Path_P8_PredmetPostoji` | termin s predmetom „Fizika“ | „Fizika“, 100 | P8: 1-2-5-6-8-9-10-11-12-14-15-17-19-21-9-22-23 |
| **TC-09** | `Condition_PredmetNePostoji_Crtica` | `idPredmeta = 99` | „—“ | P9: 1-2-5-6-8-9-10-11-13-14-15-17-19-21-9-22-23 |
| **TC-10** | `Statement_Vikend_DodajeDoplatu` | subota, uživo | 120 | P10: 1-2-5-6-8-9-10-14-16-17-19-21-9-22-23 |
| **TC-11** | `Mcdc_Vikend (nedjelja)` | nedjelja, uživo | 120 | P11: 1-2-5-6-8-9-10-14-15-16-17-19-21-9-22-23 |
| **TC-12** | `DataFlow_PocetnaPaOnline` | srijeda, online | 90 | P12: 1-2-5-6-8-9-10-14-15-17-18-19-21-9-22-23 |
| **TC-13** | `DataFlow_LastMinute` | za 2 h, uživo | 85 (vikendom 102) | P13: 1-2-5-6-8-9-10-14-15-17-19-20-21-9-22-23 |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  ![Test Runner](dodatak_izvjestaju/mehmed_sisic/test_runner.png)

![Code Coverage](dodatak_izvjestaju/mehmed_sisic/code_coverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** BenchmarkDotNet 0.15.8 (broj iteracija određuje automatski), SQLite baza u memoriji sa 100 termina.


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `9d8f78b` | Početno stanje metode | 5,335 ms | 396,09 KB | 16 | 46 |
| **1. Jedan upit za predmete** | `bdf9d96` | `FindAsync` u petlji zamijenjen je jednim upitom prije petlje i pretragom u rječniku. | 2,412 ms | 222,77 KB | 15 | 44 |
| **2. Izdvajanje iz petlje i početni kapacitet** | `a4f781a` | `DateTime.Now.AddHours(24)` računa se jednom prije petlje, a rječnicima je zadan početni kapacitet. | 2,279 ms | 208,96 KB | 15 | 44 |
| **3. `AsNoTracking`** | `e694c5a` | Isključeno je praćenje objekata za upite koji samo čitaju termine i predmete. | 1,602 ms | 143,94 KB | 15 | 44 |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `e694c5a`

 **Kratka analiza (maksimalno 4 rečenice):** Vrijeme je smanjeno s 5,335 ms na 1,602 ms (oko 3,3 puta), a alocirana memorija s 396,09 KB na 143,94 KB (za oko 64 %), pri čemu su najviše doprinijeli jedan upit za predmete i `AsNoTracking`. Druga tehnika smanjila je memoriju za oko 6 %, dok je razlika u vremenu mala i približna grešci mjerenja. McCabe metrika pala je sa 16 na 15 jer je izraz `p?.naziv ?? "—"` zamijenjen izrazom sa samo `??`. Indeks održavanja pao je sa 46 na 44 jer metoda sada ima više linija koda (54–55 umjesto 48) i veći coupling (32 umjesto 29).

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `3e469f4`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Replace Magic Number | Data Level: Replace a magic number with a named constant | Uvedene konstante za koeficijente, broj sati i naziv nepoznatog predmeta. |
| **2.** | Extract Boolean Function | Statement Level: Move a complex boolean expression into a well-named boolean function | Uslovi izdvojeni u `SmijeBiratiTermin`, `JeTutor` i `JeVikend`. |
| **3.** | Extract Method | Routine Level: Extract a routine | Upiti izdvojeni u `DohvatiSlobodneTermine` i `DohvatiPredmeteTermina`. |
| **4.** | Move Method | Class Interface: Move a routine to another class | Izračun cijene premješten u klasu `CjenovnikTermina`. |
| **5.** | Substitute Algorithm | Routine Level: Substitute a simple algorithm for a complex algorithm | `foreach` petlja zamijenjena LINQ izrazom `ToDictionary`. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 15 | 3 | -12 |
| **Broj linija koda (LOC)** | 55 | 16 | -39 |
| **Indeks održavanja (MI)** | 44 | 63 | +19 |

 **Screenshot finalnog stanja Code Metrics alata:**
  ![Code Metrics nakon refaktoringa](dodatak_izvjestaju/mehmed_sisic/code_metrics_final.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** Metoda je sada kratak pregled koraka (provjera pristupa, dohvat podataka, izračun cijene), pa je znatno čitljivija, a coupling je pao sa 32 na 15. Kompleksnost nije nestala iz sistema, nego je raspoređena u manje metode s jednom odgovornošću, koje je lakše testirati i mijenjati. Ponašanje je ostalo isto, što potvrđuju test ekvivalentnosti i svih 828 testova.
