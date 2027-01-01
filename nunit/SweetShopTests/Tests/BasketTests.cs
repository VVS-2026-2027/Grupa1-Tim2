using NUnit.Framework;
using SweetShopTests.Pages;

namespace SweetShopTests.Tests;

public class BasketTests : BaseTest
{
    private static BasketPage BasketWith(params int[] ids)
    {
        var sweets = new SweetsPage().Open();
        foreach (var id in ids) sweets.Add(id);
        return new BasketPage().Open();
    }

    [TestCase(TestName = "TC-6 Pregled dostupnih slatkiša")]
    public void TC_6_PregledSlatkisa() =>
        Assert.That(new SweetsPage().Open().ProductCount, Is.EqualTo(16));

    [TestCase(TestName = "TC-7 Dodavanje proizvoda u korpu")]
    public void TC_7_DodavanjeProizvoda()
    {
        var basket = BasketWith(1);
        Assert.That(basket.Count, Is.EqualTo("1"));
        Assert.That(basket.Items, Does.Contain("Chocolate Cups"));
    }

    [TestCase(TestName = "TC-8 Dodavanje više proizvoda u korpu")]
    public void TC_8_ViseProizvoda() =>
        Assert.That(BasketWith(1, 2).Count, Is.EqualTo("2"));

    [TestCase(TestName = "TC-9 Prikaz ukupne cijene korpe")]
    public void TC_9_UkupnaCijena()
    {
        var basket = BasketWith(1);
        basket.ChooseStandard();
        Assert.That(basket.Total, Is.EqualTo("£2.99"));
    }

    [TestCase(TestName = "TC-10 Uklanjanje pojedinačnog proizvoda")]
    public void TC_10_Uklanjanje()
    {
        var basket = BasketWith(1, 2);
        basket.RemoveFirst();
        Assert.That(basket.Count, Is.EqualTo("1"));
    }

    [TestCase(TestName = "TC-11 Pražnjenje kompletne korpe")]
    public void TC_11_Praznjenje()
    {
        var basket = BasketWith(1, 2);
        basket.Empty();
        Assert.That(basket.Count, Is.EqualTo("0"));
    }

    [TestCase(TestName = "TC-12 Odabir besplatnog preuzimanja")]
    public void TC_12_Preuzimanje()
    {
        var basket = BasketWith(1);
        basket.ChooseStandard();
        basket.ChooseCollect();
        Assert.That(basket.CollectSelected, Is.True);
        Assert.That(basket.Total, Is.EqualTo("£1.00"));
    }

    [TestCase(TestName = "TC-13 Odabir standardne dostave")]
    public void TC_13_StandardnaDostava()
    {
        var basket = BasketWith(1);
        basket.ChooseStandard();
        Assert.That(basket.StandardSelected, Is.True);
    }
}
