# Izvještaj – Projektni zadatak III (Verifikacija i validacija softvera)

* **Tim / Grupa:** Grupa1-Tim2
* **Članovi tima:**

| Ime i prezime | Broj indeksa | GitHub korisničko ime |
| :--- | :---: | :--- |
| Rasim Ćesko | 19743 | rcesko1 |
| Mehmed Šišić | 19738 | msisic2 |
| Sunita Tahirović | 19509 | stahirovic |
| Hana Hodžić | 19720 | hhodzic9 |

* **Testirana aplikacija (UI, zadaci 1 i 2):** Sweet Shop – https://sweetshop.vivrichards.co.uk/
* **Testirana aplikacija (API i load, zadaci 3 i 4):** Contact List App – https://thinking-tester-contact-list.herokuapp.com/
* **Testiny projekat:** [link]

---

## 0. Opis aplikacije

**Kratki opis (maksimalno 4 rečenice):** Sweet Shop je demo web prodavnica slatkiša s namjerno ubačenim greškama, namijenjena testerima za vježbu. Contact List App je aplikacija u kojoj se registrovani korisnik prijavljuje i upravlja svojim kontaktima, a koristi se za učenje testiranja. Druga aplikacija je uzeta za API i load testiranje jer Sweet Shop za to nije pogodan.

## 1. Funkcionalno black-box testiranje (Testiny)

Za funkcionalno testiranje odabrana je aplikacija Sweet Shop, demo web prodavnica slatkiša. Testiranje je provedeno black-box pristupom, bez uvida u izvorni kod aplikacije. Testni slučajevi definisani su na osnovu dostupnih funkcionalnosti aplikacije, a zatim organizovani u testni plan i izvršeni kroz Testiny.

- **Link na test plan:** https://app.testiny.io/SS/testplans
- **Link na test run:** https://app.testiny.io/SS/testruns/tr/1

### 1.1. Testirani slučajevi

Ukupno je definisano i izvršeno 19 funkcionalnih testnih slučajeva.

| Testiny ID | Naziv testnog slučaja | Rezultat |
| :---: | :--- | :---: |
| TC-1 | Prijava s ispravnim podacima | Passed |
| TC-2 | Prijava s pogrešnom lozinkom | Failed |
| TC-3 | Prijava s neispravnom e-mail adresom | Passed |
| TC-4 | Prikaz korisničkog dashboarda | Passed |
| TC-5 | Prikaz prethodnih narudžbi | Passed |
| TC-6 | Pregled dostupnih slatkiša | Passed |
| TC-7 | Dodavanje proizvoda u korpu | Passed |
| TC-8 | Dodavanje više proizvoda u korpu | Passed |
| TC-9 | Prikaz ukupne cijene korpe | Failed |
| TC-10 | Uklanjanje pojedinačnog proizvoda | Passed |
| TC-11 | Pražnjenje kompletne korpe | Passed |
| TC-12 | Odabir besplatnog preuzimanja | Passed |
| TC-13 | Odabir standardne dostave | Passed |
| TC-14 | Unos neispravnog promo koda | Passed |
| TC-15 | Slanje forme s neispravnim podacima | Passed |
| TC-16 | Uspješno kreiranje narudžbe | Passed |
| TC-17 | Kreiranje narudžbe s praznom korpom | Failed |
| TC-18 | Slanje pitanja Sweetie chatbotu | Failed |
| TC-19 | Evidentiranje nove narudžbe na dashboardu | Failed |

### 1.2. Primijenjene tehnike black-box testiranja

| Tehnika | Funkcionalnost | Testiny ID |
| :--- | :--- | :---: |
| Particioniranje ekvivalencije | Prijava korisnika | TC-1, TC-2, TC-3 |
| Particioniranje ekvivalencije | Validacija promo koda | TC-14 |
| Particioniranje ekvivalencije | Validacija podataka za narudžbu | TC-15 |
| Pozitivno testiranje | Dodavanje proizvoda i kreiranje narudžbe | TC-7, TC-8, TC-16 |
| Negativno testiranje | Kreiranje narudžbe s praznom korpom | TC-17 |
| Provjera obračuna | Izračun ukupne cijene korpe | TC-9 |
| Testiranje stanja aplikacije | Evidentiranje narudžbi na dashboardu | TC-4, TC-5, TC-19 |

### 1.3. Prijavljeni nedostaci

Tokom izvršavanja testnih slučajeva identifikovano je pet nedostataka, koji su evidentirani kao GitHub issues s oznakom `bug`.

| Testiny ID | Naziv nedostatka | Opis |
| :---: | :--- | :--- |
| TC-2 | Prijava omogućena s pogrešnom lozinkom | Sistem omogućava prijavu korisnika i kada je unesena pogrešna lozinka. |
| TC-9 | Pogrešan izračun ukupne cijene korpe | Prikazana ukupna cijena ne odgovara zbiru cijena proizvoda i troška dostave. |
| TC-17 | Kreiranje narudžbe s praznom korpom | Sistem omogućava kreiranje narudžbe iako korpa ne sadrži proizvode. |
| TC-18 | Chatbot ne odgovara na korisničke poruke | Nakon slanja poruke chatbot prikazuje obavještenje da trenutno ne može odgovoriti. |
| TC-19 | Nova narudžba nije evidentirana na dashboardu | Nakon kreiranja narudžbe i ponovne prijave, broj narudžbi i ukupna potrošnja na dashboardu ostaju nepromijenjeni. |

### 1.4. Rezultati izvršavanja

Test Run u Testinyju obuhvata ukupno 19 testnih slučajeva. Svi testni slučajevi su izvršeni, pri čemu je 14 testova uspješno prošlo, dok je 5 testova označeno kao neuspješno zbog uočenih nedostataka u aplikaciji.

| Rezultat | Broj testova | Procenat |
| :--- | :---: | :---: |
| Passed | 14 | 74% |
| Failed | 5 | 26% |
| Blocked | 0 | 0% |
| Skipped | 0 | 0% |
| Not Run | 0 | 0% |
| **Ukupno** | **19** | **100%** |

### 1.5. Dokaz izvršavanja

Na slici je prikazan završeni Test Run u Testinyju, sa pregledom rezultata svih 19 testnih slučajeva.

![Rezultati funkcionalnog testiranja u Testinyju](dodatak_izvjestaju/test_run.png)
---

## 2. Automatizacija testova

### 2.1. Selenium IDE

* **Putanja do .side fajla:** `/selenium-ide/SweetShop.side`

| Testiny ID | Naziv testa u Selenium IDE | Rezultat izvršavanja |
| :---: | :--- | :---: |
| TC-1 | TC-1 Prijava s ispravnim podacima | Passed |
| TC-2 | TC-2 Prijava s pogrešnom lozinkom | Failed |
| TC-3 | TC-3 Prijava s neispravnom e-mail adresom | Passed |
| TC-4 | TC-4 Prikaz korisničkog dashboarda | Passed |
| TC-5 | TC-5 Prikaz prethodnih narudžbi | Passed |
| TC-6 | TC-6 Pregled dostupnih slatkiša | Passed |
| TC-7 | TC-7 Dodavanje proizvoda u korpu | Passed |
| TC-8 | TC-8 Dodavanje više proizvoda u korpu | Passed |
| TC-9 | TC-9 Prikaz ukupne cijene korpe | Failed |
| TC-10 | TC-10 Uklanjanje pojedinačnog proizvoda | Passed |
| TC-11 | TC-11 Pražnjenje kompletne korpe | Passed |
| TC-12 | TC-12 Odabir besplatnog preuzimanja | Passed |
| TC-13 | TC-13 Odabir standardne dostave | Passed |
| TC-14 | TC-14 Unos neispravnog promo koda | Passed |
| TC-15 | TC-15 Slanje forme s neispravnim podacima | Passed |
| TC-16 | TC-16 Uspješno kreiranje narudžbe | Passed |
| TC-17 | TC-17 Kreiranje narudžbe s praznom korpom | Failed |
| TC-18 | TC-18 Slanje pitanja Sweetie chatbotu | Failed |
| TC-19 | TC-19 Evidentiranje nove narudžbe na dashboardu | Failed |

**Screenshot izvršavanja test suitea:**

![Selenium IDE](dodatak_izvjestaju/selenium-ide.png)

![Selenium IDE, nastavak](dodatak_izvjestaju/selenium-ide-2.png)

### 2.2. NUnit Selenium

* **Putanja do NUnit projekta:** `/nunit/SweetShopTests`
* **Commit hash sa implementiranim testovima:** `2eec9f8`

| Testiny ID | Naziv test metode (Klasa.Metoda) | Rezultat izvršavanja |
| :---: | :--- | :---: |
| TC-1 | LoginTests.TC_1_IspravnaPrijava | Passed |
| TC-2 | LoginTests.TC_2_PogresnaLozinka | Failed |
| TC-3 | LoginTests.TC_3_NeispravanEmail | Passed |
| TC-4 | LoginTests.TC_4_Dashboard | Passed |
| TC-5 | LoginTests.TC_5_PrethodneNarudzbe | Passed |
| TC-6 | BasketTests.TC_6_PregledSlatkisa | Passed |
| TC-7 | BasketTests.TC_7_DodavanjeProizvoda | Passed |
| TC-8 | BasketTests.TC_8_ViseProizvoda | Passed |
| TC-9 | BasketTests.TC_9_UkupnaCijena | Failed |
| TC-10 | BasketTests.TC_10_Uklanjanje | Passed |
| TC-11 | BasketTests.TC_11_Praznjenje | Passed |
| TC-12 | BasketTests.TC_12_Preuzimanje | Passed |
| TC-13 | BasketTests.TC_13_StandardnaDostava | Passed |
| TC-14 | CheckoutTests.TC_14_NeispravanPromoKod | Passed |
| TC-15 | CheckoutTests.TC_15_NeispravniPodaci | Passed |
| TC-16 | CheckoutTests.TC_16_UspjesnaNarudzba | Passed |
| TC-17 | CheckoutTests.TC_17_PraznaKorpa | Failed |
| TC-18 | CheckoutTests.TC_18_Chatbot | Failed |
| TC-19 | CheckoutTests.TC_19_NarudzbaNaDashboardu | Failed |

### 2.3. Primijenjeni dizajn paterni

| Patern | Klasa / klase u kodu | Uloga u projektu (1 rečenica) |
| :--- | :--- | :--- |
| **Page Object Model** | BasePage, LoginPage, DashboardPage, SweetsPage, BasketPage, CheckoutPage, ChatPage | Lokatori i akcije svake stranice izdvojeni su iz testova. |
| **Singleton** | Driver | Osigurava da u jednom trenutku postoji samo jedna instanca WebDrivera. |

### 2.4. Dokaz izvršavanja
**Screenshot Test Explorera (svi NUnit testovi):**

![Test Explorer](dodatak_izvjestaju/nunit.png)

### 2.5. Diskusija
Selenium IDE je brži za pravljenje jednostavnih testova, ali je njegova komanda `type` u novom Firefoxu prijavljivala grešku, pa je unos zamijenjen skriptom. NUnit traži više koda, ali se zahvaljujući POM paternu lakše održava. Oba pristupa dala su iste rezultate: 14 testova prolazi, a TC-2, TC-9, TC-17, TC-18 i TC-19 padaju zbog grešaka u aplikaciji.

---

## 3. API testiranje (Postman)

* **Testirana aplikacija (API):** Contact List App – https://thinking-tester-contact-list.herokuapp.com/
* **Putanja do kolekcije:** `/postman/contact-list.postman_collection.json`
* **GitHub Actions workflow:** `/.github/workflows/api-tests.yml`
* **Link na uspješan workflow run:** https://github.com/VVS-2026-2027/Grupa1-Tim2/actions/runs/52756586818/job/163286513489
* **Komanda za lokalno izvršavanje:** `postman collection run ./postman/contact-list.postman_collection.json`

### 3.1. Pregled API testova

| Request | HTTP metoda | Endpoint | Funkcionalnost (GitHub issue) | Šta testovi provjeravaju |
| :--- | :---: | :--- | :---: | :--- |
| Registracija | POST | `/users` | Registracija [#39] | status 201, token vraćen |
| Registracija - postojeći email | POST | `/users` | Registracija [#39] | status 400 |
| Login | POST | `/users/login` | Prijava [#40] | status 200, token vraćen |
| Login - pogrešna lozinka | POST | `/users/login` | Prijava [#40] | status 401 |
| Profil | GET | `/users/me` | Profil [#41] | status 200, email odgovara |
| Izmjena profila | PATCH | `/users/me` | Profil [#41] | status 200, ime izmijenjeno |
| Profil bez tokena | GET | `/users/me` | Profil [#41] | status 401 |
| Dodaj kontakt | POST | `/contacts` | Dodavanje kontakta [#42] | status 201, ID vraćen |
| Dodaj kontakt - bez imena | POST | `/contacts` | Dodavanje kontakta [#42] | status 400 |
| Dodaj kontakt - bez tokena | POST | `/contacts` | Dodavanje kontakta [#42] | status 401 |
| Lista kontakata | GET | `/contacts` | Pregled kontakata [#43] | status 200, lista sadrži novi kontakt |
| Jedan kontakt | GET | `/contacts/{id}` | Pregled kontakata [#43] | status 200, tačno ime |
| Potpuna izmjena | PUT | `/contacts/{id}` | Izmjena kontakta [#44] | status 200, ime izmijenjeno |
| Djelimična izmjena | PATCH | `/contacts/{id}` | Izmjena kontakta [#44] | status 200, prezime izmijenjeno |
| Obriši kontakt | DELETE | `/contacts/{id}` | Brisanje kontakta [#45] | status 200 |
| Obrisani kontakt ne postoji | GET | `/contacts/{id}` | Brisanje kontakta [#45] | status 404 |
| Logout | POST | `/users/logout` | Odjava [#46] | status 200 |
| Token ne važi nakon logouta | GET | `/users/me` | Odjava [#46] | status 401 |
| Ponovni login | POST | `/users/login` | Prijava [#40] | status 200, token vraćen |
| Obriši korisnika | DELETE | `/users/me` | Brisanje korisnika [#47] | status 200 |

Ukupno: 20 zahtjeva, 30 provjera (assertions), 0 neuspjelih.

### 3.2. Dokaz izvršavanja
**Screenshot rezultata workflow runa (tab Actions):**

![Workflow run](dodatak_izvjestaju/workflow-run.png)

---

## 4. Load testiranje

* **Alat:** Grafana k6 (v2.4.0)
* **Skripta:** `/load-test/contact-list-load-test.js`
* **Izvještaji alata:** `/load-test/izvjestaj.html` (grafovi), `/load-test/rezultati.txt` (statistika)

### 4.1. Konfiguracija testa

| Parametar | Vrijednost |
| :--- | :--- |
| **Testirani URL / scenarij** | https://thinking-tester-contact-list.herokuapp.com – lista kontakata, dodavanje, pregled i brisanje kontakta, uz pauzu od 1 s nakon svakog koraka |
| **Broj virtuelnih korisnika (max)** | 20 |
| **Ramp-up** | 0 → 20 korisnika za 1 min |
| **Trajanje testa** | 3 min (1 min ramp-up, 1 min 30 s sa 20 korisnika, 30 s ramp-down) |
| **Kriteriji prolaznosti** | p(95) vremena odziva < 1000 ms, neuspjelih zahtjeva < 1% |

### 4.2. Rezultati

| Metrika | Vrijednost |
| :--- | :---: |
| **Prosječno vrijeme odziva** | 142,76 ms |
| **Maksimalno vrijeme odziva** | 446,18 ms |
| **95. percentil vremena odziva** | 156,78 ms |
| **Propusnost (zahtjeva/s)** | 12,98 |
| **Ukupan broj zahtjeva** | 2430 |
| **Procenat neuspjelih zahtjeva** | 0% |

**Grafovi (vrijeme odziva i broj korisnika kroz vrijeme):**

![Grafovi load testa](dodatak_izvjestaju/load-test-grafovi.png)

### 4.3. Analiza rezultata
**Kratka analiza (maksimalno 4 rečenice):** Oba kriterija su ispunjena: 95% zahtjeva je završeno za najviše 156,78 ms i nijedan od 2430 zahtjeva nije bio neuspješan. Propusnost je rasla zajedno s brojem korisnika i pri 20 korisnika se ustalila na oko 17–18 zahtjeva/s, dok je prosjek od 12,98 niži jer obuhvata i ramp-up i ramp-down. Prosječno vrijeme odziva je pri porastu broja korisnika ostalo na oko 140–160 ms, a povremeni skokovi se vide samo u višim percentilima i nisu vezani za najveće opterećenje. Aplikacija je zato stabilna do 20 istovremenih korisnika, ali njena granica nije određena jer veće opterećenje nije testirano.
