using NUnit.Framework;
using SweetShopTests.Core;

namespace SweetShopTests.Tests;

public abstract class BaseTest
{
    [SetUp]
    public void SetUp() => Driver.Instance.Manage().Window.Maximize();

    // Svaki test dobija čist browser (prazna korpa, bez prijave).
    [TearDown]
    public void TearDown() => Driver.Quit();
}
