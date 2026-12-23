using Earn_Learn.Enums;
using Earn_Learn.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Earn_Learn.Controllers
{
    public partial class StudentController
    {
        // Code tuning 2: izraz izdvojen iz petlje i zadan pocetni kapacitet rjecnika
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

            var idPredmeta = termini
                .Where(t => t.idPredmeta.HasValue)
                .Select(t => t.idPredmeta!.Value)
                .Distinct()
                .ToList();
            var predmeti = await _context.Predmet
                .Where(p => idPredmeta.Contains(p.id))
                .ToDictionaryAsync(p => p.id, p => p.naziv);

            var terminPredmeti = new Dictionary<int, string>(termini.Count);
            var cijeneTermina = new Dictionary<int, double>(termini.Count);
            var granicaLastMinute = DateTime.Now.AddHours(24);
            foreach (var t in termini)
            {
                if (t.idPredmeta.HasValue)
                    terminPredmeti[t.id] = predmeti.GetValueOrDefault(t.idPredmeta.Value) ?? "—";

                double cijena = t.cijena;
                var dan = t.datumIVrijeme.DayOfWeek;

                if (dan == DayOfWeek.Saturday || dan == DayOfWeek.Sunday)
                    cijena *= 1.20;

                if (t.tipInstrukcija == TipInstrukcija.Online)
                    cijena *= 0.90;

                if (t.datumIVrijeme <= granicaLastMinute)
                    cijena *= 0.85;

                cijeneTermina[t.id] = Math.Round(cijena, 2);
            }

            ViewBag.Tutor = tutor;
            ViewBag.TerminPredmeti = terminPredmeti;
            ViewBag.CijeneTermina = cijeneTermina;
            return View(termini);
        }
    }
}
