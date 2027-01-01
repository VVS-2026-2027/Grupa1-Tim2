using OpenQA.Selenium;

namespace SweetShopTests.Pages;

public class CheckoutPage : BasePage
{
    public void FillOrder(string email)
    {
        // Ime i prezime na stranici imaju isti id ("name").
        foreach (var field in Web.FindElements(By.Id("name"))) field.SendKeys("Test");
        Type(By.Id("email"), email);
        Type(By.Id("address"), "Testna 1");
        Type(By.Id("zip"), "71000");
        Type(By.Id("cc-name"), "Test Test");
        Type(By.Id("cc-number"), "4111111111111111");
        Type(By.Id("cc-expiration"), "12/30");
        Type(By.Id("cc-cvv"), "123");
    }

    public void Confirm() => Click(By.CssSelector("form.needs-validation button[type='submit']"));

    public void RedeemPromo(string code)
    {
        Type(By.Id("promoCodeInput"), code);
        Click(By.CssSelector("#promoForm button[type='submit']"));
    }

    public bool PromoRejected => Find(By.Id("promoCodeInput")).GetAttribute("class").Contains("is-invalid");
    public bool FormValidated => Find(By.CssSelector("form.needs-validation")).GetAttribute("class").Contains("was-validated");
    public bool OrderPlaced => Web.PageSource.Contains("has been placed");
}
