using Earn_Learn.Data;
using Earn_Learn.Enums;
using Earn_Learn.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Earn_Learn.Security;


namespace Earn_Learn.Controllers
{
    [RoleOnly(Uloga.SystemManager)]
    public class SystemManagerController : Controller
    {
        private readonly UserManager<Korisnik> _userManager;
        private readonly ApplicationDbContext _context;

        public SystemManagerController(UserManager<Korisnik> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.SystemManager)
                return RedirectToAction("Index", "Home");

            int neverifikovaniTutori = await _context.Users
                .CountAsync(u => u.Uloga == Uloga.Tutor && u.VerifikovanTutor != true);
            int otvorenePrijave = await _context.Prijava
                .CountAsync(p => p.Status != StatusPrijave.Rijeseno);

            // Provizija SM-a = transakcije gdje je idTutora == SM-ov id (10% od svake isplate)
            var smIds = await _context.Users
                .Where(u => u.Uloga == Uloga.SystemManager)
                .Select(u => u.Id)
                .ToListAsync();

            var model = new AdminDashboardViewModel
            {
                UkupnoKorisnika = await _context.Users.CountAsync(),
                UkupnoTutora = await _context.Users.CountAsync(u => u.Uloga == Uloga.Tutor && u.VerifikovanTutor == true),
                AktivnihSesija = await _context.Termin.CountAsync(t => t.datumIVrijeme >= DateTime.Now),
                UkupanPromet = await _context.Transakcija
                    .Where(t => smIds.Contains(t.idTutora) && t.statusPlacanja == StatusPlacanja.Uspjesno)
                    .SumAsync(t => t.iznos),
                MjesecniPromet = await _context.Transakcija
                    .Where(t => smIds.Contains(t.idTutora) &&
                                t.statusPlacanja == StatusPlacanja.Uspjesno &&
                                t.datumUplate.Month == DateTime.Now.Month &&
                                t.datumUplate.Year == DateTime.Now.Year)
                    .SumAsync(t => t.iznos),
                ZahtjevaNCekanju = neverifikovaniTutori + otvorenePrijave
            };

            return View(model);
        }

        [Authorize]
        public async Task<IActionResult> Zahtjevi()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.SystemManager)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [Authorize]
        public async Task<IActionResult> Prijave()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.SystemManager)
                return RedirectToAction("Index", "Home");

            var prijave = await _context.Prijava
                .OrderByDescending(p => p.DatumPrijave)
                .ToListAsync();

            return View(prijave);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ObrisiPrijavu(int id)
        {
            var prijava = await _context.Prijava.FindAsync(id);
            if (prijava != null)
            {
                _context.Prijava.Remove(prijava);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Prijave));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DodajPrijavu(string naslov, string opis)
        {
            if (!string.IsNullOrWhiteSpace(naslov))
            {
                _context.Prijava.Add(new Prijava
                {
                    Naslov = naslov,
                    Opis = opis ?? "",
                    DatumPrijave = DateTime.UtcNow,
                    Status = StatusPrijave.Prijavljeno
                });
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Prijave));
        }

        // ── VERIFIKACIJA TUTORA ──
        [Authorize]
        public async Task<IActionResult> ZahtjeviZaVerifikaciju()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.SystemManager)
                return RedirectToAction("Index", "Home");

            var tutori = await _context.Users
                .Where(u => u.Uloga == Uloga.Tutor && u.VerifikovanTutor != true)
                .ToListAsync();

            var tutoriSaPredmetima = new List<TutorSaPredmetima>();
            foreach (var tutor in tutori)
            {
                var idPredmeta = await _context.KorisnikPredmet
                    .Where(kp => kp.idKorisnika == tutor.Id)
                    .Select(kp => kp.idPredmeta)
                    .ToListAsync();

                var predmeti = await _context.Predmet
                    .Where(p => idPredmeta.Contains(p.id))
                    .ToListAsync();

                var predmetiNaCekanju = new List<Predmet>();
                if (!string.IsNullOrEmpty(tutor.PredmetiNaCekanjuJson))
                {
                    var ids = System.Text.Json.JsonSerializer.Deserialize<List<int>>(tutor.PredmetiNaCekanjuJson);
                    if (ids != null)
                        predmetiNaCekanju = await _context.Predmet
                            .Where(p => ids.Contains(p.id))
                            .ToListAsync();
                }

                Predmet? predmetNaCekanju = null;
                if (tutor.PredmetNaCekanjaId.HasValue)
                    predmetNaCekanju = await _context.Predmet.FindAsync(tutor.PredmetNaCekanjaId.Value);

                tutoriSaPredmetima.Add(new TutorSaPredmetima
                {
                    Tutor = tutor,
                    Predmeti = predmeti,
                    PredmetiNaCekanju = predmetiNaCekanju,
                    PredmetNaCekanju = predmetNaCekanju
                });
            }

            var model = new VerifikacijaViewModel
            {
                TutoriNaCekanju = tutoriSaPredmetima,
                BrojVerifikovanih = await _context.Users
                    .CountAsync(u => u.Uloga == Uloga.Tutor && u.VerifikovanTutor == true)
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifikujTutora(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return NotFound();

            int dodano = 0;
            int preskoceno = 0;

            tutor.VerifikovanTutor = true;
            tutor.PredmetiNaCekanjuJson ??= "[]";

            if (!string.IsNullOrEmpty(tutor.PredmetiNaCekanjuJson) && tutor.PredmetiNaCekanjuJson != "[]")
            {
                var ids = System.Text.Json.JsonSerializer.Deserialize<List<int>>(tutor.PredmetiNaCekanjuJson);
                if (ids != null)
                {
                    foreach (var predmetId in ids)
                    {
                        var postoji = await _context.KorisnikPredmet
                            .AnyAsync(kp => kp.idKorisnika == tutor.Id && kp.idPredmeta == predmetId);
                        if (!postoji)
                        {
                            _context.KorisnikPredmet.Add(new KorisnikPredmet
                            {
                                idKorisnika = tutor.Id,
                                idPredmeta = predmetId
                            });
                            dodano++;
                        }
                        else
                        {
                            preskoceno++;
                        }
                    }
                }
                tutor.PredmetiNaCekanjuJson = "[]";
            }

            if (tutor.PredmetNaCekanjaId.HasValue)
            {
                var vecPostoji = await _context.KorisnikPredmet
                    .AnyAsync(kp => kp.idKorisnika == tutor.Id
                                 && kp.idPredmeta == tutor.PredmetNaCekanjaId.Value);
                if (!vecPostoji)
                {
                    _context.KorisnikPredmet.Add(new KorisnikPredmet
                    {
                        idKorisnika = tutor.Id,
                        idPredmeta = tutor.PredmetNaCekanjaId.Value
                    });
                    dodano++;
                }
                else
                {
                    preskoceno++;
                }
                tutor.PredmetNaCekanjaId = null;
            }

            await _userManager.UpdateAsync(tutor);
            await _context.SaveChangesAsync();

            var poruka = $"Tutor {tutor.Ime} {tutor.Prezime} je uspješno verifikovan.";
            int ukupno = dodano + preskoceno;
            if (ukupno > 0)
            {
                int procenat = dodano * 100 / ukupno;
                poruka += $" Dodano predmeta: {dodano} od {ukupno} ({procenat}%).";
            }
            TempData["Uspjeh"] = poruka;

            return RedirectToAction(nameof(ZahtjeviZaVerifikaciju));
        }

        // ---------- Code tuning, tehnika 1 ----------
        // Tehnika 1: eliminacija ponovljenih upita u petlji (N+1). Postojeći predmeti tutora
        // učitavaju se jednom (lijeno, tek kad zatreba) u HashSet, a provjera je O(1) Contains.
        [NonAction]
        public async Task<IActionResult> VerifikujTutora1(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return NotFound();

            int dodano = 0;
            int preskoceno = 0;

            tutor.VerifikovanTutor = true;
            tutor.PredmetiNaCekanjuJson ??= "[]";
            HashSet<int>? postojeci = null;

            if (!string.IsNullOrEmpty(tutor.PredmetiNaCekanjuJson) && tutor.PredmetiNaCekanjuJson != "[]")
            {
                var ids = System.Text.Json.JsonSerializer.Deserialize<List<int>>(tutor.PredmetiNaCekanjuJson);
                if (ids != null)
                {
                    foreach (var predmetId in ids)
                    {
                        postojeci ??= await UcitajPostojecePredmete1(tutor.Id);
                        if (!postojeci.Contains(predmetId))
                        {
                            _context.KorisnikPredmet.Add(new KorisnikPredmet
                            {
                                idKorisnika = tutor.Id,
                                idPredmeta = predmetId
                            });
                            dodano++;
                        }
                        else
                        {
                            preskoceno++;
                        }
                    }
                }
                tutor.PredmetiNaCekanjuJson = "[]";
            }

            if (tutor.PredmetNaCekanjaId.HasValue)
            {
                postojeci ??= await UcitajPostojecePredmete1(tutor.Id);
                if (!postojeci.Contains(tutor.PredmetNaCekanjaId.Value))
                {
                    _context.KorisnikPredmet.Add(new KorisnikPredmet
                    {
                        idKorisnika = tutor.Id,
                        idPredmeta = tutor.PredmetNaCekanjaId.Value
                    });
                    dodano++;
                }
                else
                {
                    preskoceno++;
                }
                tutor.PredmetNaCekanjaId = null;
            }

            await _userManager.UpdateAsync(tutor);
            await _context.SaveChangesAsync();

            var poruka = $"Tutor {tutor.Ime} {tutor.Prezime} je uspješno verifikovan.";
            int ukupno = dodano + preskoceno;
            if (ukupno > 0)
            {
                int procenat = dodano * 100 / ukupno;
                poruka += $" Dodano predmeta: {dodano} od {ukupno} ({procenat}%).";
            }
            TempData["Uspjeh"] = poruka;

            return RedirectToAction(nameof(ZahtjeviZaVerifikaciju));
        }

        private async Task<HashSet<int>> UcitajPostojecePredmete1(string idTutora)
        {
            var veze = await _context.KorisnikPredmet
                .Where(kp => kp.idKorisnika == idTutora)
                .ToListAsync();
            return veze.Select(kp => kp.idPredmeta).ToHashSet();
        }

        // ---------- Code tuning, tehnika 2 ----------
        // Tehnika 2: smanjenje količine učitanih podataka. Umjesto cijelih entiteta (praćenih u
        // change trackeru) učitava se samo kolona idPredmeta uz AsNoTracking.
        [NonAction]
        public async Task<IActionResult> VerifikujTutora2(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return NotFound();

            int dodano = 0;
            int preskoceno = 0;

            tutor.VerifikovanTutor = true;
            tutor.PredmetiNaCekanjuJson ??= "[]";
            HashSet<int>? postojeci = null;

            if (!string.IsNullOrEmpty(tutor.PredmetiNaCekanjuJson) && tutor.PredmetiNaCekanjuJson != "[]")
            {
                var ids = System.Text.Json.JsonSerializer.Deserialize<List<int>>(tutor.PredmetiNaCekanjuJson);
                if (ids != null)
                {
                    foreach (var predmetId in ids)
                    {
                        postojeci ??= await UcitajPostojecePredmete2(tutor.Id);
                        if (!postojeci.Contains(predmetId))
                        {
                            _context.KorisnikPredmet.Add(new KorisnikPredmet
                            {
                                idKorisnika = tutor.Id,
                                idPredmeta = predmetId
                            });
                            dodano++;
                        }
                        else
                        {
                            preskoceno++;
                        }
                    }
                }
                tutor.PredmetiNaCekanjuJson = "[]";
            }

            if (tutor.PredmetNaCekanjaId.HasValue)
            {
                postojeci ??= await UcitajPostojecePredmete2(tutor.Id);
                if (!postojeci.Contains(tutor.PredmetNaCekanjaId.Value))
                {
                    _context.KorisnikPredmet.Add(new KorisnikPredmet
                    {
                        idKorisnika = tutor.Id,
                        idPredmeta = tutor.PredmetNaCekanjaId.Value
                    });
                    dodano++;
                }
                else
                {
                    preskoceno++;
                }
                tutor.PredmetNaCekanjaId = null;
            }

            await _userManager.UpdateAsync(tutor);
            await _context.SaveChangesAsync();

            var poruka = $"Tutor {tutor.Ime} {tutor.Prezime} je uspješno verifikovan.";
            int ukupno = dodano + preskoceno;
            if (ukupno > 0)
            {
                int procenat = dodano * 100 / ukupno;
                poruka += $" Dodano predmeta: {dodano} od {ukupno} ({procenat}%).";
            }
            TempData["Uspjeh"] = poruka;

            return RedirectToAction(nameof(ZahtjeviZaVerifikaciju));
        }

        private async Task<HashSet<int>> UcitajPostojecePredmete2(string idTutora)
        {
            var predmeti = await _context.KorisnikPredmet
                .AsNoTracking()
                .Where(kp => kp.idKorisnika == idTutora)
                .Select(kp => kp.idPredmeta)
                .ToListAsync();
            return predmeti.ToHashSet();
        }

        // ---------- Code tuning, tehnika 3 ----------
        // Tehnika 3: izdvajanje invarijanti petlje u lokalne varijable (tutor.Id, nullable .Value)
        // i grupno dodavanje novih veza jednim AddRange umjesto Add po stavci.
        [NonAction]
        public async Task<IActionResult> VerifikujTutora3(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return NotFound();

            int dodano = 0;
            int preskoceno = 0;

            tutor.VerifikovanTutor = true;
            tutor.PredmetiNaCekanjuJson ??= "[]";
            string tutorId = tutor.Id;
            HashSet<int>? postojeci = null;
            var noveVeze = new List<KorisnikPredmet>();

            if (!string.IsNullOrEmpty(tutor.PredmetiNaCekanjuJson) && tutor.PredmetiNaCekanjuJson != "[]")
            {
                var ids = System.Text.Json.JsonSerializer.Deserialize<List<int>>(tutor.PredmetiNaCekanjuJson);
                if (ids != null)
                {
                    foreach (var predmetId in ids)
                    {
                        postojeci ??= await UcitajPostojecePredmete2(tutorId);
                        if (!postojeci.Contains(predmetId))
                        {
                            noveVeze.Add(new KorisnikPredmet
                            {
                                idKorisnika = tutorId,
                                idPredmeta = predmetId
                            });
                            dodano++;
                        }
                        else
                        {
                            preskoceno++;
                        }
                    }
                }
                tutor.PredmetiNaCekanjuJson = "[]";
            }

            if (tutor.PredmetNaCekanjaId.HasValue)
            {
                int pojedinacniId = tutor.PredmetNaCekanjaId.Value;
                postojeci ??= await UcitajPostojecePredmete2(tutorId);
                if (!postojeci.Contains(pojedinacniId))
                {
                    noveVeze.Add(new KorisnikPredmet
                    {
                        idKorisnika = tutorId,
                        idPredmeta = pojedinacniId
                    });
                    dodano++;
                }
                else
                {
                    preskoceno++;
                }
                tutor.PredmetNaCekanjaId = null;
            }

            if (noveVeze.Count > 0)
                _context.KorisnikPredmet.AddRange(noveVeze);

            await _userManager.UpdateAsync(tutor);
            await _context.SaveChangesAsync();

            var poruka = $"Tutor {tutor.Ime} {tutor.Prezime} je uspješno verifikovan.";
            int ukupno = dodano + preskoceno;
            if (ukupno > 0)
            {
                int procenat = dodano * 100 / ukupno;
                poruka += $" Dodano predmeta: {dodano} od {ukupno} ({procenat}%).";
            }
            TempData["Uspjeh"] = poruka;

            return RedirectToAction(nameof(ZahtjeviZaVerifikaciju));
        }

        // ---------- Refaktoring (polazište: VerifikujTutora3) ----------
        // Ponašanje je identično VerifikujTutora3, a struktura je razložena na male metode s jasnim nazivima.
        private const string PrazanJsonNiz = "[]";
        private const int PunProcenat = 100;

        [NonAction]
        public async Task<IActionResult> VerifikujTutora4(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (!JeTutor(tutor))
                return NotFound();

            tutor.VerifikovanTutor = true;
            tutor.PredmetiNaCekanjuJson ??= PrazanJsonNiz;

            var obrada = new ObradaPredmeta(() => UcitajPostojecePredmete2(tutor.Id));
            await ObradiListuPredmetaNaCekanju(tutor, obrada);
            await ObradiPojedinacniPredmetNaCekanju(tutor, obrada);
            _context.KorisnikPredmet.AddRange(obrada.NoveVeze);

            await _userManager.UpdateAsync(tutor);
            await _context.SaveChangesAsync();

            TempData["Uspjeh"] = NapraviPorukuUspjeha(tutor, obrada);
            return RedirectToAction(nameof(ZahtjeviZaVerifikaciju));
        }

        private static bool JeTutor([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] Korisnik? korisnik)
        {
            return korisnik != null && korisnik.Uloga == Uloga.Tutor;
        }

        private static bool ImaListuPredmetaNaCekanju(string? json)
        {
            return !string.IsNullOrEmpty(json) && json != PrazanJsonNiz;
        }

        private async Task ObradiListuPredmetaNaCekanju(Korisnik tutor, ObradaPredmeta obrada)
        {
            if (!ImaListuPredmetaNaCekanju(tutor.PredmetiNaCekanjuJson))
                return;

            var predmetiNaCekanju = System.Text.Json.JsonSerializer.Deserialize<List<int>>(tutor.PredmetiNaCekanjuJson);
            foreach (var idPredmeta in predmetiNaCekanju ?? new List<int>())
                await obrada.DodajAkoNePostoji(tutor.Id, idPredmeta);

            tutor.PredmetiNaCekanjuJson = PrazanJsonNiz;
        }

        private async Task ObradiPojedinacniPredmetNaCekanju(Korisnik tutor, ObradaPredmeta obrada)
        {
            if (!tutor.PredmetNaCekanjaId.HasValue)
                return;

            await obrada.DodajAkoNePostoji(tutor.Id, tutor.PredmetNaCekanjaId.Value);
            tutor.PredmetNaCekanjaId = null;
        }

        private static string NapraviPorukuUspjeha(Korisnik tutor, ObradaPredmeta obrada)
        {
            var poruka = $"Tutor {tutor.Ime} {tutor.Prezime} je uspješno verifikovan.";
            if (obrada.Ukupno == 0)
                return poruka;

            int procenatDodanih = obrada.Dodano * PunProcenat / obrada.Ukupno;
            return poruka + $" Dodano predmeta: {obrada.Dodano} od {obrada.Ukupno} ({procenatDodanih}%).";
        }

        // Stanje i pravilo dodavanja predmeta tutoru (lista i pojedinačni predmet koriste istu logiku).
        // Postojeći predmeti se učitavaju lijeno, tek pri prvom predmetu koji treba provjeriti.
        private sealed class ObradaPredmeta
        {
            private readonly Func<Task<HashSet<int>>> _ucitajPostojecePredmete;
            private HashSet<int>? _postojeciPredmeti;

            public ObradaPredmeta(Func<Task<HashSet<int>>> ucitajPostojecePredmete)
            {
                _ucitajPostojecePredmete = ucitajPostojecePredmete;
            }

            public List<KorisnikPredmet> NoveVeze { get; } = new();
            public int Dodano { get; private set; }
            public int Preskoceno { get; private set; }
            public int Ukupno => Dodano + Preskoceno;

            public async Task DodajAkoNePostoji(string idTutora, int idPredmeta)
            {
                _postojeciPredmeti ??= await _ucitajPostojecePredmete();

                if (_postojeciPredmeti.Contains(idPredmeta))
                {
                    Preskoceno++;
                    return;
                }

                NoveVeze.Add(new KorisnikPredmet { idKorisnika = idTutora, idPredmeta = idPredmeta });
                Dodano++;
            }
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OdbijTutora(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return NotFound();

            await _userManager.DeleteAsync(tutor);

            TempData["Uspjeh"] = "Zahtjev za verifikaciju je odbijen i nalog je obrisan.";
            return RedirectToAction(nameof(ZahtjeviZaVerifikaciju));
        }

        [Authorize]
        public async Task<IActionResult> PrilogTutora(string id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.SystemManager)
                return RedirectToAction("Index", "Home");

            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return NotFound();

            return View(tutor);
        }

        public async Task<IActionResult> Index()
        {
            var manageri = await _context.Users
                .Where(k => k.Uloga == Uloga.SystemManager)
                .ToListAsync();
            return View(manageri);
        }

        public async Task<IActionResult> Detalji(string id)
        {
            var manager = await _userManager.FindByIdAsync(id);
            if (manager == null || manager.Uloga != Uloga.SystemManager)
                return NotFound();

            return View(manager);
        }

        public IActionResult Kreiraj() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kreiraj(string ime, string prezime, string email, string lozinka)
        {
            var korisnik = new Korisnik
            {
                Ime = ime,
                Prezime = prezime,
                Email = email,
                UserName = email,
                Uloga = Uloga.SystemManager,
                DatumRegistracije = DateTime.UtcNow,
                PredmetiNaCekanjuJson = "[]" // ← FIX
            };

            var rezultat = await _userManager.CreateAsync(korisnik, lozinka);
            if (rezultat.Succeeded)
                return RedirectToAction(nameof(Index));

            foreach (var greska in rezultat.Errors)
                ModelState.AddModelError("", greska.Description);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Obrisi(string id)
        {
            var manager = await _userManager.FindByIdAsync(id);
            if (manager == null || manager.Uloga != Uloga.SystemManager)
                return NotFound();

            await _userManager.DeleteAsync(manager);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> UpravljajKorisnicima(string? pretraga)
        {
            var korisnici = _context.Users
                .Where(u => u.Uloga != Uloga.SystemManager)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(pretraga))
                korisnici = korisnici.Where(u =>
                    u.Ime.Contains(pretraga) ||
                    u.Prezime.Contains(pretraga) ||
                    u.Email.Contains(pretraga));

            ViewBag.Pretraga = pretraga;
            return View(await korisnici.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ObrisiKorisnika(string id)
        {
            var korisnik = await _userManager.FindByIdAsync(id);
            if (korisnik != null)
                await _userManager.DeleteAsync(korisnik);
            return RedirectToAction(nameof(UpravljajKorisnicima));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UrediKorisnika(string id, string ime, string prezime, string email)
        {
            var korisnik = await _userManager.FindByIdAsync(id);
            if (korisnik == null) return NotFound();

            korisnik.Ime = ime;
            korisnik.Prezime = prezime;
            korisnik.Email = email;
            korisnik.UserName = email;
            korisnik.PredmetiNaCekanjuJson ??= "[]"; // ← FIX

            await _userManager.UpdateAsync(korisnik);
            return RedirectToAction(nameof(UpravljajKorisnicima));
        }

        public async Task<IActionResult> UpravljajPredmetima(string? pretraga)
        {
            var predmeti = _context.Predmet.AsQueryable();

            if (!string.IsNullOrWhiteSpace(pretraga))
                predmeti = predmeti.Where(p => p.naziv.Contains(pretraga));

            ViewBag.Pretraga = pretraga;
            ViewBag.UkupnoPredmeta = await _context.Predmet.CountAsync();

            var maxId = await _context.Predmet.MaxAsync(x => x.id);
            ViewBag.NovihPredmeta = await _context.Predmet.CountAsync(p => p.id > maxId - 3);

            ViewBag.BrojTutoraPoP = await _context.KorisnikPredmet
                .Where(kp => _context.Users.Any(u => u.Id == kp.idKorisnika && u.Uloga == Uloga.Tutor))
                .GroupBy(kp => kp.idPredmeta)
                .Select(g => new { id = g.Key, count = g.Count() })
                .ToDictionaryAsync(x => x.id, x => x.count);

            return View(await predmeti.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DodajPredmet(string naziv)
        {
            if (!string.IsNullOrWhiteSpace(naziv))
            {
                _context.Predmet.Add(new Predmet { naziv = naziv });
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(UpravljajPredmetima));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UrediPredmet(int id, string naziv)
        {
            var predmet = await _context.Predmet.FindAsync(id);
            if (predmet == null) return NotFound();
            predmet.naziv = naziv;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(UpravljajPredmetima));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ObrisiPredmet(int id)
        {
            var predmet = await _context.Predmet.FindAsync(id);
            if (predmet != null)
            {
                _context.Predmet.Remove(predmet);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(UpravljajPredmetima));
        }

    }
}