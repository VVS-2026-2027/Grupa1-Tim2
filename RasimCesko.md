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

 **Git commit hash sa implementiranim testovima:** `[unijeti hash]`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | `[Da/Ne]` | `[npr. /]` |  
| **Branch (Decision) coverage** | `[Da/Ne]` | `[npr. /]` |  |
| **Condition coverage** | `[Da/Ne]` | `[npr. Nema složenih uslova ili primijenjeno]` | |
| **MCDC coverage** | `[Da/Ne]` | `[npr. Nema složenih uslova ili primijenjeno]` | |
| **Loop coverage** | `[Da/Ne]` | `[npr. Nema petlji]` | |
| **Data flow coverage** | `[Da/Ne]` | `[npr. Nema složenih uslova ili primijenjeno]` | |
| **Path coverage** | `[Da/Ne]` | `[npr. Beskonačan broj puteva zbog petlje]` |  |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `NazivTesta_1` | `[ulaz]` | `[izlaz]` | `[npr. 1 -> 2 -> 4 -> 8]` |
| **TC-02** | `NazivTesta_2` | `[ulaz]` | `[izlaz]` | `[npr. 1 -> 2 -> 3 -> 5 -> 8]` |
| **TC-03** | `[...]` | `[...]` | `[...]` | `[...]` |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  `(slika)`

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `[npr. BenchmarkDotNet / Stopwatch (navesti broj iteracija)]`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `[hash]` | Početno stanje metode | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **1. [Naziv tehnike 1]** | `[hash]` | `[šta je urađeno]` | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **2. [Naziv tehnike 2]** | `[hash]` | `[šta je urađeno]` | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **3. [Naziv tehnike 3]** | `[hash]` | `[šta je urađeno]` | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `[unijeti hash]`
 **Kratka analiza (maksimalno 4 rečenice):** `[Prokomentarisati utjecaj tuninga na brzinu/memoriju i objasniti zašto je došlo do promjene McCabe metrike i Indeksa održavanja.]`

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `[unijeti hash]`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | `[npr. Extract Method]` | `[npr. Stavka 4 - Preduga metoda]` | `[Izdvojen blok za validaciju u zasebnu metodu]` |
| **2.** | `[npr. Replace Magic Number]` | `[npr. Stavka 12 - Magični brojevi]` | `[Uvedene konstante za koeficijente]` |
| **3.** | `[...]` | `[...]` | `[...]` |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `[broj]` | `[broj]` | `[npr. -4]` |
| **Broj linija koda (LOC)** | `[broj]` | `[broj]` | `[npr. -12]` |
| **Indeks održavanja (MI)** | `[broj]` | `[broj]` | `[npr. +15]` |

 **Screenshot finalnog stanja Code Metrics alata:**
  `(slika)`

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** `[Kako je refaktoring utjecao na čitljivost i metrike?]`