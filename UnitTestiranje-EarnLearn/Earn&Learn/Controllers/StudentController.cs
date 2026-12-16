                .Where(o => o.idKorisnika == user.Id)
                .OrderByDescending(o => o.datumSlanja)
                .ToListAsync();

foreach (var o in obavjestenja.Where(o => !o.procitano))
    o.procitano = true;
await _context.SaveChangesAsync();

return View(obavjestenja);
        }

        [Authorize]
[HttpGet]
public async Task<IActionResult> DohvatiObavjestenja()
{
    var user = await _userManager.GetUserAsync(User);
    if (user == null) return Unauthorized();

    var obavjestenja = await _context.Obavjestenje
        .Where(o => o.idKorisnika == user.Id)
        .OrderByDescending(o => o.datumSlanja)
        .Take(10)
        .Select(o => new {
            o.id,
            o.naslov,
            o.sadrzaj,
            o.datumSlanja,
            o.procitano
        })
        .ToListAsync();

    return Json(obavjestenja);
}

[Authorize]
[HttpGet]
public async Task<IActionResult> BrojObavjestenja()
{
    var user = await _userManager.GetUserAsync(User);
    if (user == null) return Unauthorized();

    var broj = await _context.Obavjestenje
        .CountAsync(o => o.idKorisnika == user.Id && !o.procitano);

    return Json(new { broj });
}

[Authorize]
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> OznaciProcitanim(int id)
{
    var user = await _userManager.GetUserAsync(User);
    if (user == null) return Unauthorized();

    var obavjestenje = await _context.Obavjestenje
        .FirstOrDefaultAsync(o => o.id == id && o.idKorisnika == user.Id);

    if (obavjestenje != null)
    {
        obavjestenje.procitano = true;
        await _context.SaveChangesAsync();
    }

    return Ok();
}

[Authorize]
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> OznaciSveProcitanim()
{
    var user = await _userManager.GetUserAsync(User);
    if (user == null) return Unauthorized();

    var neprocitana = await _context.Obavjestenje
        .Where(o => o.idKorisnika == user.Id && !o.procitano)
        .ToListAsync();

    foreach (var o in neprocitana)
        o.procitano = true;

    await _context.SaveChangesAsync();
    return Ok();
}
    }
}

namespace Earn_Learn.Controllers
{
    public class TutorSearchDto
    {
        public string Id { get; set; } = "";
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
        public double ProsjecnaOcjena { get; set; }
        public double CijenaPoSatu { get; set; }
        public int BrojOdrzanihCasova { get; set; }
        public double Rang { get; set; }
        public List<string> Predmeti { get; set; } = new();
    }
}