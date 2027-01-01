using NUnit.Framework;
using SweetShopTests.Pages;

namespace SweetShopTests.Tests;

public class CheckoutTests : BaseTest
{
    private static CheckoutPage BasketPageWith(bool addProduct)
    {
        var sweets = new SweetsPage().Open();
        if (addProduct) sweets.Add(1);
        new BasketPage().Open();
        return new CheckoutPage();
    }

    private static CheckoutPage Order(bool addProduct, string email = "test@test.com")
    {
        var page = BasketPageWith(addProduct);
        page.FillOrder(email);
        page.Confirm();
        return page;
    }

    [TestCase(TestName = "TC-14 Unos neispravnog promo koda")]
    public void TC_14_NeispravanPromoKod()
    {
        var page = BasketPageWith(true);
        page.RedeemPromo("INVALID123");
        Assert.That(page.PromoRejected, Is.True);
    }

    [TestCase(TestName = "TC-15 Slanje forme s neispravnim podacima")]
    public void TC_15_NeispravniPodaci()
    {
        var page = Order(true, "neispravan");
        Assert.That(page.FormValidated, Is.True);
        Assert.That(page.OrderPlaced, Is.False);
    }

    [TestCase(TestName = "TC-16 Uspješno kreiranje narudžbe")]
    public void TC_16_UspjesnaNarudzba() =>
        Assert.That(Order(true).OrderPlaced, Is.True);

    [TestCase(TestName = "TC-17 Kreiranje narudžbe s praznom korpom")]
    public void TC_17_PraznaKorpa() =>
        Assert.That(Order(false).OrderPlaced, Is.False);

    [TestCase(TestName = "TC-18 Slanje pitanja Sweetie chatbotu")]
    public void TC_18_Chatbot()
    {
        var chat = new ChatPage().Open();
        Assert.That(chat.InputEnabled, Is.True, "Chatbot ne prima poruke");
        Assert.That(chat.Ask("What sweets do you have?"), Does.Not.Contain("Sorry"));
    }

    [TestCase(TestName = "TC-19 Evidentiranje nove narudžbe na dashboardu")]
    public void TC_19_NarudzbaNaDashboardu()
    {
        void Login()
        {
            var login = new LoginPage().Open();
            login.Login("oneorder@sweetshop.local", "qwerty");
            Assert.That(login.ReachedDashboard(), Is.True);
        }

        Login();
        Order(true);
        Login();
        Assert.That(new DashboardPage().OrderCount, Is.EqualTo("2"));
    }
}
