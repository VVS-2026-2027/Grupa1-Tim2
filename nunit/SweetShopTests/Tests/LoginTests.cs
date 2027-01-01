using NUnit.Framework;
using SweetShopTests.Pages;

namespace SweetShopTests.Tests;

public class LoginTests : BaseTest
{
    private const string Email = "oneorder@sweetshop.local";

    private static LoginPage LoginAs(string email, string password)
    {
        var page = new LoginPage().Open();
        page.Login(email, password);
        return page;
    }

    [TestCase(TestName = "TC-1 Prijava s ispravnim podacima")]
    public void TC_1_IspravnaPrijava() =>
        Assert.That(LoginAs(Email, "qwerty").ReachedDashboard(), Is.True);

    [TestCase(TestName = "TC-2 Prijava s pogrešnom lozinkom")]
    public void TC_2_PogresnaLozinka() =>
        Assert.That(LoginAs(Email, "pogresna123").ReachedDashboard(), Is.False);

    [TestCase(TestName = "TC-3 Prijava s neispravnom e-mail adresom")]
    public void TC_3_NeispravanEmail() =>
        Assert.That(LoginAs("neispravan", "qwerty").EmailErrorShown, Is.True);

    [TestCase(TestName = "TC-4 Prikaz korisničkog dashboarda")]
    public void TC_4_Dashboard()
    {
        LoginAs(Email, "qwerty");
        Assert.That(new DashboardPage().Email, Is.EqualTo(Email));
    }

    [TestCase(TestName = "TC-5 Prikaz prethodnih narudžbi")]
    public void TC_5_PrethodneNarudzbe()
    {
        LoginAs(Email, "qwerty");
        var dashboard = new DashboardPage();
        Assert.That(dashboard.OrderCount, Is.EqualTo("1"));
        Assert.That(dashboard.OrderRows, Is.EqualTo(1));
    }
}
