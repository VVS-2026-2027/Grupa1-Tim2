using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SweetShopTests.Core;

// Singleton: u jednom trenutku postoji samo jedan browser.
public static class Driver
{
    private static IWebDriver? _instance;

    public static IWebDriver Instance => _instance ??= new ChromeDriver();

    public static void Quit()
    {
        _instance?.Quit();
        _instance = null;
    }
}
