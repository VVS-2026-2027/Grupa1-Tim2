using OpenQA.Selenium;

namespace SweetShopTests.Pages;

public class DashboardPage : BasePage
{
    public string Email => Find(By.Id("accountEmail")).Text;
    public string OrderCount => Find(By.Id("accountOrderCount")).Text;
    public int OrderRows => Web.FindElements(By.CssSelector("#transactionsBody tr")).Count;
}
