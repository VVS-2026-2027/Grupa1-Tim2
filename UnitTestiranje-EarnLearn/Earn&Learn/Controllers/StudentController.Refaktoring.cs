using Earn_Learn.Enums;
using Earn_Learn.Models;
using Earn_Learn.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Earn_Learn.Controllers
{
    public partial class StudentController
    {
        private const string NepoznatPredmet = "—";

        public async Task<IActionResult> OdaberiTerminRefaktorisano(string tutorId)
        {
            if (!SmijeBiratiTermin(await _userManager.GetUserAsync(User)))
                return View("PristupOdbijen");

            var tutor = await _context.Users.FindAsync(tutorId);
            if (!JeTutor(tutor))
                return NotFound();

            var termini = await DohvatiSlobodneTermine(tutorId);

            ViewBag.Tutor = tutor;
            ViewBag.TerminPredmeti = await DohvatiPredmeteTermina(termini);
            ViewBag.CijeneTermina = CjenovnikTermina.IzracunajCijene(termini);
            return View("OdaberiTermin", termini);
        }

        private static bool SmijeBiratiTermin(Korisnik? korisnik) =>
            korisnik is { Uloga: Uloga.Student or Uloga.Tutor };

        private static bool JeTutor(Korisnik? korisnik) =>
            korisnik is { Uloga: Uloga.Tutor };

        private Task<List<Termin>> DohvatiSlobodneTermine(string tutorId) =>
            _context.Termin.AsNoTracking()
                .Where(t => t.idTutora == tutorId
                         && t.status == StatusTermina.Slobodan
                         && t.datumIVrijeme >= DateTime.Now)
                .OrderBy(t => t.datumIVrijeme)
                .ToListAsync();

        private async Task<Dictionary<int, string>> DohvatiPredmeteTermina(List<Termin> termini)
        {
            var terminiSPredmetom = termini.Where(t => t.idPredmeta.HasValue).ToList();
            var idPredmeta = terminiSPredmetom.Select(t => t.idPredmeta!.Value).Distinct().ToList();
            var nazivi = await _context.Predmet.AsNoTracking()
                .Where(p => idPredmeta.Contains(p.id))
                .ToDictionaryAsync(p => p.id, p => p.naziv);

            return terminiSPredmetom.ToDictionary(
                t => t.id,
                t => nazivi.GetValueOrDefault(t.idPredmeta!.Value) ?? NepoznatPredmet);
        }
    }
}
