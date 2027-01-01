using OpenQA.Selenium;

namespace SweetShopTests.Pages;

public class SweetsPage : BasePage
{
    public SweetsPage Open() { Go("sweets"); Find(By.CssSelector(".addItem")); return this; }

    public int ProductCount => Web.FindElements(By.CssSelector(".addItem")).Count;

    public void Add(int id) => Click(By.CssSelector($".addItem[data-id='{id}']"));

    public string BadgeText => Find(By.CssSelector(".badge-success")).Text;
}
