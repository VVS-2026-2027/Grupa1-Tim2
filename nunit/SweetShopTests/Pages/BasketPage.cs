using OpenQA.Selenium;

namespace SweetShopTests.Pages;

public class BasketPage : BasePage
{
    public BasketPage Open() { Go("basket"); return this; }

    public string Count => Find(By.Id("basketCount")).Text;
    public string Total => Find(By.CssSelector("#basketItems strong")).Text;
    public string Items => Find(By.Id("basketItems")).Text;
    public bool StandardSelected => Find(By.Id("exampleRadios2")).Selected;
    public bool CollectSelected => Find(By.Id("exampleRadios1")).Selected;

    public void ChooseStandard() => Click(By.CssSelector("label[for='exampleRadios2']"));
    public void ChooseCollect() => Click(By.CssSelector("label[for='exampleRadios1']"));

    public void RemoveFirst()
    {
        Click(By.LinkText("Delete Item"));
        Wait.Until(d => d.SwitchTo().Alert()).Accept();
    }

    public void Empty()
    {
        Click(By.LinkText("Empty Basket"));
        Wait.Until(d => d.SwitchTo().Alert()).Accept();
    }
}
