using System.Security.Claims;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Earn_Learn.Controllers;
using Earn_Learn.Data;
using Earn_Learn.Enums;
using Earn_Learn.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

BenchmarkRunner.Run<OdaberiTerminBenchmark>();

[InProcess]
[MemoryDiagnoser]
public class OdaberiTerminBenchmark
{
    private SqliteConnection _veza = null!;
    private DbContextOptions<ApplicationDbContext> _opcije = null!;

    [GlobalSetup]
    public void Priprema()
    {
        // SQLite u memoriji: pravi SQL upiti, bez uticaja diska
        _veza = new SqliteConnection("DataSource=:memory:");
        _veza.Open();
        _opcije = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_veza).Options;

        using var baza = new ApplicationDbContext(_opcije);
        baza.Database.EnsureCreated(); // ubacuje i predmete (HasData)
        baza.Users.Add(new Korisnik { Id = "t1", UserName = "t1", Uloga = Uloga.Tutor });
        for (var i = 1; i <= 100; i++)
        {
            baza.Termin.Add(new Termin
            {
                id = i,
                idTutora = "t1",
                idPredmeta = i % 20 + 1,
                status = StatusTermina.Slobodan,
                tipInstrukcija = (TipInstrukcija)(i % 3),
                datumIVrijeme = DateTime.Now.AddDays(2).AddHours(i),
                cijena = 20
            });
        }
        baza.SaveChanges();
    }

    [GlobalCleanup]
    public void Ciscenje() => _veza.Dispose();

    [Benchmark(Baseline = true)]
    public Task<IActionResult> Baseline() => Pokreni(c => c.OdaberiTermin("t1"));

    [Benchmark]
    public Task<IActionResult> Tuning1() => Pokreni(c => c.OdaberiTermin1("t1"));

    [Benchmark]
    public Task<IActionResult> Tuning2() => Pokreni(c => c.OdaberiTermin2("t1"));

    [Benchmark]
    public Task<IActionResult> Tuning3() => Pokreni(c => c.OdaberiTermin3("t1"));

    // Novi kontekst za svako pozivanje, kao kod svakog HTTP zahtjeva
    private async Task<IActionResult> Pokreni(Func<StudentController, Task<IActionResult>> metoda)
    {
        using var baza = new ApplicationDbContext(_opcije);
        using var korisnici = new LazniUserManager(new UserStore<Korisnik>(baza));
        return await metoda(new StudentController(korisnici, baza));
    }
}

public class LazniUserManager(IUserStore<Korisnik> store)
    : UserManager<Korisnik>(store, null!, null!, null!, null!, null!, null!, null!, null!)
{
    private static readonly Korisnik Student = new() { Id = "s1", Uloga = Uloga.Student };

    public override Task<Korisnik?> GetUserAsync(ClaimsPrincipal principal) =>
        Task.FromResult<Korisnik?>(Student);
}
