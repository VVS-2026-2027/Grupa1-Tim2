using Earn_Learn.Controllers;
using Earn_Learn.Data;
using Earn_Learn.Enums;
using Earn_Learn.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Security.Claims;

namespace Earn_Learn.Tests
{
    [TestClass]
    public class OdaberiTerminTuningTests
    {
        // Provjera da optimizovane verzije daju isti rezultat kao originalna metoda
        [TestMethod]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        public async Task Tuning_IstiRezultatKaoOriginal(int verzija)
        {
            var opcije = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            using var baza = new ApplicationDbContext(opcije);
            baza.Users.Add(new Korisnik { Id = "t1", UserName = "t1", Uloga = Uloga.Tutor });
            baza.Predmet.Add(new Predmet { id = 1, naziv = "Matematika" });
            int?[] predmeti = [1, 99, null, 1, 1, 1, 1];
            for (var i = 0; i < predmeti.Length; i++)
            {
                baza.Termin.Add(new Termin
                {
                    id = i + 1, idTutora = "t1", idPredmeta = predmeti[i], cijena = 100,
                    status = StatusTermina.Slobodan,
                    tipInstrukcija = (TipInstrukcija)(i % 3),
                    datumIVrijeme = DateTime.Now.AddHours(2 + 24 * i)
                });
            }
            baza.SaveChanges();

            var um = new Mock<UserManager<Korisnik>>(
                new Mock<IUserStore<Korisnik>>().Object, null!, null!, null!, null!, null!, null!, null!, null!);
            um.Setup(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
              .ReturnsAsync(new Korisnik { Id = "s1", Uloga = Uloga.Student });

            var original = new StudentController(um.Object, baza);
            var novi = new StudentController(um.Object, baza);
            var ocekivano = (ViewResult)await original.OdaberiTermin("t1");
            var dobijeno = (ViewResult)await (verzija switch
            {
                1 => novi.OdaberiTermin1("t1"),
                2 => novi.OdaberiTermin2("t1"),
                3 => novi.OdaberiTermin3("t1"),
                _ => novi.OdaberiTerminRefaktorisano("t1")
            });

            CollectionAssert.AreEqual(
                ((List<Termin>)ocekivano.Model!).Select(t => t.id).ToList(),
                ((List<Termin>)dobijeno.Model!).Select(t => t.id).ToList());
            CollectionAssert.AreEquivalent(
                (Dictionary<int, string>)original.ViewBag.TerminPredmeti,
                (Dictionary<int, string>)novi.ViewBag.TerminPredmeti);
            CollectionAssert.AreEquivalent(
                (Dictionary<int, double>)original.ViewBag.CijeneTermina,
                (Dictionary<int, double>)novi.ViewBag.CijeneTermina);
        }
    }
}
