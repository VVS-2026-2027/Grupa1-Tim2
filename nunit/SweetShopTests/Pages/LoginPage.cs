using OpenQA.Selenium;

namespace SweetShopTests.Pages;

public class LoginPage : BasePage
{
    public LoginPage Open() { Go("login"); return this; }

    public void Login(string email, string password)
    {
        Type(By.Id("exampleInputEmail"), email);
        Type(By.Id("exampleInputPassword"), password);
        Click(By.Id("btn_login"));
    }

    public bool EmailErrorShown => Find(By.CssSelector(".invalid-email")).Displayed;

    // Čeka do 5 s da se otvori dashboard.
    public bool ReachedDashboard()
    {
        try { return Wait.Until(d => d.FindElements(By.Id("accountEmail")).Count > 0); }
        catch (WebDriverTimeoutException) { return false; }
    }
}
