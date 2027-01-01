using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SweetShopTests.Core;
using System;

namespace SweetShopTests.Pages;

public abstract class BasePage
{
    private const string BaseUrl = "https://sweetshop.vivrichards.co.uk/";
    protected IWebDriver Web => Driver.Instance;
    protected WebDriverWait Wait => new(Web, TimeSpan.FromSeconds(5));

    protected void Go(string path) => Web.Navigate().GoToUrl(BaseUrl + path);
    protected IWebElement Find(By by) => Wait.Until(d => d.FindElement(by));
    protected void Click(By by) => Find(by).Click();
    protected void Type(By by, string text) => Find(by).SendKeys(text);
}
