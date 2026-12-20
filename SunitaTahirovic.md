# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)
 
* **Ime i prezime studenta:** Sunita Tahirović
* **Broj indeksa:** 19509
* **Tim / Grupa:** Grupa1-Tim2
* **Analizirana metoda:** `StudentController.PretraziTutore()`
 
---
 
## 0. Proširenje metode
 
Metoda ima ručno određenu ciklomatsku kompleksnost V(G) = 16, što je iznad minimuma od 7, pa proširenje metode nije bilo potrebno. Metoda se kompajlira bez izmjena.
 
## 1. McCabe metrika i kontrolni graf
 
**Početni Git commit hash (baseline):** `3036170`
 
### 1.1. Poređenje ručnog proračuna i IDE alata
 
| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | `16` | `19` | Razlika +3. Vjerovatni uzrok: Code Metrics broji i operator `??` (npr. `ProsjecnaOcjena ?? 0`), a ručni obračun po konvenciji sa predavanja broji samo if, petlje, `&&` i `\|\|`. |
| **Broj linija koda (LOC)** | - | `69` (source) / `31` (executable) | - |
| **Indeks održavanja (MI)** | - | `40` | Zelena zona (≥ 20), ali najniža među metodama klase vidljivim na screenshotu (ostale 46–85). |
| **Dubina nasljeđivanja / Coupling** | - | Class coupling = `23`; Depth of Inheritance nije prikazan na nivou metode | Metoda koristi 23 različita tipa. |
 
### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):**
 
  ![CFG](dodatak_izvjestaja/SunitaTahirovic/CFG_PretraziTutore.jpg)
 
* **Screenshot IDE Code Metrics alata:**
 
  ![Code Metrics](dodatak_izvjestaja/SunitaTahirovic/CodeMetrics_baseline.png)
* **Raspisane putanje u kontrolom grafu:** bazni skup od V(G) = 16 linearno nezavisnih putanja (rang matrice grana = 16).
 
| Putanja | Čvorovi | Šta predstavlja |
| :--- | :--- | :--- |
| P1 | 1→3→4→5→6→7→8→9→12→15→18→19→21→22→26→27 | referentna: upit zadan, bez filtera, nema rezultata |
| P2 | 1→2→27 | prazan upit |
| P3 | 1→3→4→9→12→15→18→19→20→19→21→22→26→27 | 4 = T (ime) |
| P4 | 1→3→4→5→9→12→15→18→19→20→19→21→22→26→27 | 5 = T (prezime) |
| P5 | 1→3→4→5→6→9→12→15→18→19→21→22→26→27 | 6 = F |
| P6 | 1→3→4→5→6→7→9→12→15→18→19→21→22→26→27 | 7 = F |
| P7 | 1→3→4→5→6→7→8→9→10→11→12→15→18→19→20→19→21→22→26→27 | minCijena zadan, zadovoljen |
| P8 | 1→3→4→5→6→7→8→9→10→12→15→18→19→21→22→26→27 | minCijena zadan, tutor bez cijene |
| P9 | 1→3→4→5→6→7→8→9→12→13→14→15→18→19→20→19→21→22→26→27 | maxCijena zadan, zadovoljen |
| P10 | 1→3→4→5→6→7→8→9→12→13→15→18→19→21→22→26→27 | maxCijena zadan, tutor bez cijene |
| P11 | 1→3→4→5→6→7→8→9→12→15→16→17→18→19→20→19→21→22→26→27 | minRejting zadan, zadovoljen |
| P12 | 1→3→4→5→6→7→8→9→12→15→16→18→19→21→22→26→27 | minRejting zadan, tutor bez ocjene |
| P13 | 1→3→4→5→6→7→8→9→12→15→18→19→20→19→21→22→26→27 | foreach, 1 tutor |
| P14 | 1→3→4→5→6→7→8→9→12→15→18→19→20→19→20→19→21→22→23→24→23→22→26→27 | n = 2, bez zamjene |
| P15 | 1→3→4→5→6→7→8→9→12→15→18→19→20→19→20→19→21→22→23→24→25→23→22→26→27 | n = 2, zamjena |
| P16 | 1→3→4→5→6→7→8→9→12→15→18→19→20→19→20→19→20→19→21→22→23→24→23→24→25→23→22→23→24→23→22→26→27 | n = 3, više prolaza |
 
Ručni obračun: V(G) = 1 + 15 odluka (početni if 1, tekstualni uslov 4, tri filtera 6, foreach 1, dvije for petlje 2, if za zamjenu 1) = 16. Provjera: V(G) = E − N + 2 = 41 − 27 + 2 = 16.
 
### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** Ručni V(G) = 16 i IDE vrijednost 19 daleko su iznad uobičajene granice od 10, pa metoda ima previše odluka za jednu odgovornost i za bazni skup traži 16 nezavisnih testova. MI = 40 je prema Visual Studio skali još u zelenom opsegu, ali je najniži među metodama klase, a 69 linija izvornog koda (31 izvršiva) i class coupling 23 pokazuju da metoda miješa filtriranje, rangiranje, ručno sortiranje i mjerenje. Zbog ugniježđenih petlji i složenih uslova metoda se teško testira i održava, pa je dobar kandidat za tuning i refaktoring.
 
---
 
## 2. White-box testiranje
 
 **Git commit hash sa implementiranim testovima:** `3036170`
 
### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)
 
| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | Da | Testovi izvršavaju naredbe za prazan upit, tekstualnu pretragu po prezimenu i predmetu, filtere, rangiranje i ograničavanje rezultata. | PretraziTutore_PrazanUpit_VracaPraznuListu; PretraziTutore_ViseTutora_VracaIhSortiraneRangom; PretraziTutore_UpitPoNazivuPredmeta_VracaTutoraSaPredmetom; PretraziTutore_SaFilterima_VracaSamoOdgovarajuceTutore |
| **Branch (Decision) coverage** | Da| Testirani su početni uslov za prazan i null upit, tekstualna podudaranja, pojedinačni filteri i sortiranje. | PretraziTutore_PrazanUpit_VracaPraznuListu; PretraziTutore_NullUpit_VracaPraznuListu; PretraziTutore_PoPrezimenu_VracaOdgovarajucegTutora; PretraziTutore_SaFilterima_VracaSamoOdgovarajuceTutore; PretraziTutore_ViseTutora_VracaIhSortiraneRangom |
| **Condition coverage** | Da| Testovi pokrivaju dio uslova tekstualne pretrage i pojedinačnih filtera. | PretraziTutore_PoPrezimenu_VracaOdgovarajucegTutora; PretraziTutore_UpitPoNazivuPredmeta_VracaTutoraSaPredmetom; PretraziTutore_SaFilterima_VracaSamoOdgovarajuceTutore |
| **MCDC coverage** | Primjenjiva, nije ostvarena u cijelosti | MCDC je primjenjiv na složene odluke koje sadrže && i \|\|. Postojeći testovi ne dokazuju nezavisan uticaj svakog atomskog uslova na ishod odluke. | Nije potvrđen test koji ostvaruje potpunu MCDC pokrivenost. |
| **Loop coverage** | Da | Test s više tutora prolazi kroz rangiranje i sortiranje.  | PretraziTutore_ViseTutora_VracaIhSortiraneRangom |
| **Data flow coverage** | Da | Testovi koriste upit, podatke o tutorima, cijene, ocjene i broj održanih časova.| PretraziTutore_ViseTutora_VracaIhSortiraneRangom; PretraziTutore_SaFilterima_VracaSamoOdgovarajuceTutore; PretraziTutore_ViseOdPetTutora_VracaNajvisePet |
| **Path coverage** | Da | Testirano je više različitih putanja kroz metodu, ali ne sve kombinacije uslova i iteracija petlji. | Više navedenih testova zajedno. |
 
### 2.2. Dizajnirani testni slučajevi (Pregled)
 
| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `PretraziTutore_PrazanUpit_VracaPraznuListu` | `query = " "` | Prazna JSON lista | P2: 1→2→27 |
| **TC-02** | `PretraziTutore_NullUpit_VracaPraznuListu` | `query = null` | Prazna JSON lista | P2: 1→2→27 |
| **TC-03** | `PretraziTutore_ViseTutora_VracaIhSortiraneRangom` | `query = "ime"`; t1 (ocjena 5, 0 časova), t2 (ocjena 4, 10 časova), t3 (ocjena 1, 1 čas) | Redoslijed t2, t1, t3 (po rangu) | P16: …→4→9→…→18→(19→20)×3→19→21→22→23→24→(25)→…→26→27 |
| **TC-04** | `PretraziTutore_UpitPoNazivuPredmeta_VracaTutoraSaPredmetom` | `query = "matem"`; tutor povezan s predmetom Matematika | Vraća tutora s predmetom | P13: 1→3→4→5→6→7→8→9→12→15→18→19→20→19→21→22→26→27 |
| **TC-05** | `PretraziTutore_SaFilterima_VracaSamoOdgovarajuceTutore` | `minCijena = 15`; tutori t1 (10 KM, ocjena 3), t2 (20 KM, ocjena 5) i t3 (bez cijene i ocjene) | Vraća tutora od 20 KM | P7: čvorovi 9→10→11; tutor t3 pokriva P8 (10 = F) |
| **TC-06** | `PretraziTutore_SaFilterima_VracaSamoOdgovarajuceTutore` | `maxCijena = 15`; tutori t1 (10 KM, ocjena 3), t2 (20 KM, ocjena 5) i t3 (bez cijene i ocjene) | Vraća tutora od 10 KM | P9: čvorovi 12→13→14; tutor t3 pokriva P10 (13 = F) |
| **TC-07** | `PretraziTutore_SaFilterima_VracaSamoOdgovarajuceTutore` | `minRejting = 4`; tutori t1 (10 KM, ocjena 3), t2 (20 KM, ocjena 5) i t3 (bez cijene i ocjene) | Vraća tutora s ocjenom 5 | P11: čvorovi 15→16→17; tutor t3 pokriva P12 (16 = F) |
| **TC-08** | `PretraziTutore_PoPrezimenu_VracaOdgovarajucegTutora` | `query = "had"`; prezime "Hadžić" | Vraća tutora t1 | P4: 1→3→4→5→9→… (čvor 5 = T) |
| **TC-09** | `PretraziTutore_NemaRezultata_VracaPraznuListu` | `query = "nepostojeci"`; tutor postoji | Prazna JSON lista | P5/P6: 1→3→4→5→6→(7)→9→12→15→18→19→21→22→26→27 |
| **TC-10** | `PretraziTutore_ViseOdPetTutora_VracaNajvisePet` | `query = "ime"`; šest tutora odgovara | Najviše 5 tutora, najbolji rang prvi | P16 sa n = 6: …→(19→20)×6→…→26 (Take(5)) → 27 |
 
*Testovi TC-05, TC-06 i TC-07 su tri slučaja iste test metode.*
 
### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
 
  ![Test Runner](dodatak_izvjestaja/SunitaTahirovic/TestRunner.png)
 
  ![Code Coverage](dodatak_izvjestaja/SunitaTahirovic/codeCoverage.png)
 
---
 
## 3. Code Tuning (Optimizacija performansi)
 
 **Alat korišten za mjerenje:** `Stopwatch` (`System.Diagnostics`) unutar metode; vrijeme je očitavano preko `stopwatch.Elapsed.TotalMilliseconds`, a alocirana memorija kao razlika `GC.GetTotalAllocatedBytes()` prije i poslije izvršavanja, ispisana pomoću `Debug.WriteLine`. Svaka verzija metode pokrenuta je 5 puta, a u tabeli je prosjek tih 5 mjerenja. Prvi poziv nakon pokretanja aplikacije (hladni start) nije uračunat jer uključuje JIT kompajliranje i izgradnju EF upita. Sirovi ispis mjerenja je u `dodatak_izvjestaja/SunitaTahirovic/mjerenja_log.txt`.
 
### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja
 
| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `6753ac6` | Početno stanje metode | 92,568 ms | 136.363 B | ručno 16, IDE 19 | 40 |
| **1. Zamjena Bubble Sort-a ugrađenim sortiranjem** | `162e957` | Ručne ugniježđene for petlje zamijenjene sortiranjem po Rang opadajuće | 38,183 ms | 129.012 B | ručno 13, IDE 16 | 41 |
| **2. EF.Functions.Like umjesto ToLower()** | `f2c5a6f` | Tekstualna pretraga se prevodi u SQL LIKE umjesto ToLower() nad kolonama | 28,445 ms | 141.835 B | ručno 12, IDE 19 | 40 |
| **3. Rangiranje i sortiranje u bazi** | `b3a0e22` | Rang i sortiranje se računaju u bazi, uz promjenu semantike Take(20) | 35,128 ms | 144.509 B | ručno 12, IDE 19 | 41 |

Code Metrics nakon pojedinih faza: ![Faza 1](dodatak_izvjestaju/SunitaTahirovic/mjerenje1.png) ![Faza 2](dodatak_izvjestaju/SunitaTahirovic/mjerenje2.png) ![Faza 3](dodatak_izvjestaju/SunitaTahirovic/mjerenje3.png)

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `b3a0e22`
 **Kratka analiza (maksimalno 4 rečenice):** Zamjena Bubble Sorta (faza 1) smanjila je vrijeme sa 92,568 ms na 38,183 ms (−58,75%) i memoriju za 5,39%, a faza 3 (rangiranje u bazi) dala je 35,128 ms (−62,04%) uz +5,97% memorije u odnosu na baseline. Faza 2 (LIKE umjesto ToLower) izmjerena je na 28,445 ms uz +4,01% memorije, ali izmjene nisu mjerene izolovano pa se poboljšanje ne može pripisati pojedinačnoj tehnici. V(G) (IDE) je pao sa 19 na 16 u fazi 1 pa se vratio na 19, dok je MI ostao u rasponu 40–41, što pokazuje da bolje performanse ne znače nužno bolju održivost.
 
---
 
## 4. Refaktoring
 
 **Finalni Git commit hash (nakon refaktoringa):** `894de5f`
 
### 4.1. Pregled refaktoring koraka po checklisti
 
| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Replace Magic Number with Named Constant | Podatkovni nivo – zamjena magičnih brojeva imenovanim konstantama | 0.7, 0.3, 20 i 5 zamijenjeni konstantama `TEZINA_OCJENE`, `TEZINA_CASOVA`, `MAKS_BROJ_TUTORA_ZA_RANGIRANJE`, `MAKS_BROJ_REZULTATA` |
| **2.** | Extract Method | Rutinski nivo – izdvajanje dijela metode u zasebnu metodu | Kreiranje LIKE obrasca izdvojeno u `KreirajLikePattern()` |
| **3.** | Decompose Boolean Expression / Extract Method | Nivo naredbe – razlaganje složenog logičkog izraza | Tekstualni uslov izdvojen u `KreirajFilterTeksta()`, koja vraća `Expression<Func<Korisnik, bool>>` da bi EF Core mogao uslov prevesti u SQL |
 
### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)
 
| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 19 | 15 | −4 |
| **Broj linija koda (LOC)** | 68 (source), 30 (executable) | 65 (source), 28 (executable) | −3 / −2 |
| **Indeks održavanja (MI)** | 41 | 43 | +2 |
 
 **Screenshot finalnog stanja Code Metrics alata:**
 
  ![Code Metrics final](dodatak_izvjestaja/SunitaTahirovic/mjerenjeKraj.png)
 
  Test Runner nakon refaktoringa (10/10): ![Test Runner](dodatak_izvjestaja/SunitaTahirovic/prolaznostNaKraju.png)
 
### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** Refaktoring je smanjio V(G) glavne metode sa 19 na 15, LOC sa 68 na 65, a MI povećao sa 41 na 43, pa je glavni upit pregledniji. Dio složenosti nije nestao nego je prešao u pomoćne metode (`KreirajFilterTeksta()` ima V(G) = 5, `KreirajLikePattern()` 1). Testovi su nakon refaktoringa ponovo pokrenuti i svih 10 prolazi, pa vanjsko ponašanje nije promijenjeno.
