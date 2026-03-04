using GildedRose.Domain.Entities;
using GildedRose.Domain.Services;
using GildedRose.Domain.Settings;
using Microsoft.Extensions.Options;
using System;
using Xunit;

namespace GildedRoseTests.DomainServices;

public class ConjuredItemServiceTests
{
    private readonly ConjuredItemService _service;

    public ConjuredItemServiceTests()
    {
        _service = new(Options.Create(new QualitySettings { MinQuality = 0, MaxQuality = 40 }));
    }

    [Fact]
    public void UpdateSellInAndQuality_DecreasesSellInByOne()
    {
        var item = new Item 
        { 
            Name = "Conjured Mana Cake", 
            SellIn = 3, 
            Quality = 6 
        };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(2, item.SellIn);
    }

    [Fact]
    public void UpdateSellInAndQuality_DecreasesQualityByTwo()
    {
        var item = new Item
        {
            Name = "Conjured Mana Cake",
            SellIn = 3,
            Quality = 6
        };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(4, item.Quality);
    }

    [Fact]
    public void UpdateSellInAndQuality_QualityNeverGoesNegative()
    {
        var item = new Item
        {
            Name = "Conjured Mana Cake",
            SellIn = 3,
            Quality = 1
        };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(0, item.Quality);
    }

    // Verifies the method returns the same mutated instance, not a copy.
    // If ever refactored to return a new object, downstream callers relying on
    // reference equality would break.
    [Fact]
    public void UpdateSellInAndQuality_ReturnsSameItemInstance()
    {
        var item = new Item { Name = "Conjured Mana Cake", SellIn = 5, Quality = 20 };

        var result = _service.UpdateSellInAndQuality(item);

        Assert.Same(item, result);
    }

    [Fact]
    public void UpdateSellInAndQuality_QualityFlooredAtCustomMinQuality()
    {
        var service = new ConjuredItemService(Options.Create(new QualitySettings { MinQuality = 2, MaxQuality = 40 }));
        var item = new Item
        {
            Name = "Conjured Mana Cake",
            SellIn = 3,
            Quality = 3
        };

        service.UpdateSellInAndQuality(item);

        Assert.Equal(2, item.Quality);
    }

    [Fact]
    public void UpdateSellInAndQuality_ThrowsNullReferenceException_WhenItemIsNull()
    {
        Assert.Throws<NullReferenceException>(() => _service.UpdateSellInAndQuality(null!));
    }
}