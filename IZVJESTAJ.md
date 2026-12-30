# Izvještaj – Projektni zadatak III (Verifikacija i validacija softvera)

* **Tim / Grupa:** Grupa1-Tim2
* **Članovi tima:**

| Ime i prezime | Broj indeksa | GitHub korisničko ime |
| :--- | :---: | :--- |
| Rasim Ćesko | 19743 | rcesko1 |
| Mehmed Sisic | [broj] | [username] |
| Sunita Tahirovic | [broj] | [username] |
| Hana Hodzic | [broj] | [username] |

* **Testirana aplikacija (UI, zadaci 1 i 2):** Sweet Shop – https://sweetshop.vivrichards.co.uk/
* **Testirana aplikacija (API i load, zadaci 3 i 4):** Contact List App – https://thinking-tester-contact-list.herokuapp.com/
* **Testiny projekat:** [link]

---

## 0. Opis aplikacije

**Kratki opis (maksimalno 4 rečenice):** Sweet Shop je demo web prodavnica slatkiša s namjerno ubačenim greškama, namijenjena testerima za vježbu. Contact List App je aplikacija u kojoj se registrovani korisnik prijavljuje i upravlja svojim kontaktima, a koristi se za učenje testiranja. Druga aplikacija je uzeta za API i load testiranje jer Sweet Shop za to nije pogodan.

### 0.1. Testirane funkcionalnosti

| Funkcionalnost | GitHub issue | Pokrivena testovima (Testiny ID) |
| :--- | :---: | :--- |
| [funkcionalnost] | [#] | [TC-...] |

---

## 1. Funkcionalno black-box testiranje (Testiny)

* **Link na test plan:** [link]
* **Link na test run:** [link]

### 1.1. Testni slučajevi

| Testiny ID | Naziv testnog slučaja | Tehnika black-box testiranja | Funkcionalnost (GitHub issue) | Rezultat izvršavanja | Prijavljeni bug |
| :---: | :--- | :--- | :---: | :---: | :---: |
| [TC-1] | [naziv] | [tehnika] | [#] | [Passed/Failed] | [# / -] |

### 1.2. Primjena tehnika

| Tehnika | Funkcionalnost | Klase / granice / uslovi / stanja | Testiny ID |
| :--- | :--- | :--- | :---: |
| [tehnika] | [funkcionalnost] | [klase/granice] | [TC-...] |

### 1.3. Prijavljeni bugovi

| GitHub issue | Naslov | Ozbiljnost | Testiny ID |
| :---: | :--- | :---: | :---: |
| [#] | [naslov] | [Kritična/Visoka/Srednja/Niska] | [TC-...] |

### 1.4. Dokaz izvršavanja
**Screenshot pregleda test runa u Testinyju:**

(slika)

---

## 2. Automatizacija testova

### 2.1. Selenium IDE

* **Putanja do .side fajla:** [/selenium-ide/...]

| Testiny ID | Naziv testa u Selenium IDE | Rezultat izvršavanja |
| :---: | :--- | :---: |
| [TC-1] | [TC-1 naziv] | [Passed/Failed] |

**Screenshot izvršavanja test suitea:**

(slika)

### 2.2. NUnit Selenium

* **Putanja do NUnit projekta:** [/nunit/...]
* **Commit hash sa implementiranim testovima:** [hash]

| Testiny ID | Naziv test metode (Klasa.Metoda) | Rezultat izvršavanja |
| :---: | :--- | :---: |
| [TC-1] | [Klasa.Metoda] | [Passed/Failed] |

### 2.3. Primijenjeni dizajn paterni

| Patern | Klasa / klase u kodu | Uloga u projektu (1 rečenica) |
| :--- | :--- | :--- |
| **Page Object Model** | [klase] | [uloga] |
| **Singleton** | [klasa] | [uloga] |

### 2.4. Dokaz izvršavanja
**Screenshot Test Explorera (svi NUnit testovi):**

(slika)

### 2.5. Diskusija
**Kratka analiza (maksimalno 3 rečenice):** [Poređenje Selenium IDE i NUnit pristupa.]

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

* **Alat:** [naziv]

### 4.1. Konfiguracija testa

| Parametar | Vrijednost |
| :--- | :--- |
| **Testirani URL / scenarij** | [...] |
| **Broj virtuelnih korisnika (max)** | [broj] |
| **Ramp-up** | [npr. 0 → 20 korisnika za 1 min] |
| **Trajanje testa** | [npr. 3 min] |

### 4.2. Rezultati

| Metrika | Vrijednost |
| :--- | :---: |
| **Prosječno vrijeme odziva** | [ms] |
| **Maksimalno vrijeme odziva** | [ms] |
| **Propusnost (zahtjeva/s)** | [broj] |
| **Procenat neuspjelih zahtjeva** | [%] |

**Grafovi (vrijeme odziva i broj korisnika kroz vrijeme):**

(slika)

### 4.3. Analiza rezultata
**Kratka analiza (maksimalno 4 rečenice):** [analiza]
