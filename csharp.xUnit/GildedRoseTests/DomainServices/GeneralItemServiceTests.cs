using GildedRose.Domain.Entities;
using GildedRose.Domain.Services;
using GildedRose.Domain.Settings;
using Microsoft.Extensions.Options;
using System;
using Xunit;

namespace GildedRoseTests.DomainServices;

public class GeneralItemServiceTests
{
    private readonly GeneralItemService _service;

    public GeneralItemServiceTests()
    {
        _service = new(Options.Create(new QualitySettings { MinQuality = 0, MaxQuality = 40 }));
    }

    [Fact]
    public void UpdateSellInAndQuality_DecreasesSellInByOne()
    {
        var item = new Item 
        { 
            Name = "Elixir of the Mongoose", 
            SellIn = 5, 
            Quality = 7 
        };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(4, item.SellIn);
    }

    [Fact]
    public void UpdateSellInAndQuality_DecreasesQualityByOne_BeforeSellDate()
    {
        var item = new Item
        {
            Name = "Elixir of the Mongoose",
            SellIn = 5,
            Quality = 7
        };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(6, item.Quality);
    }

    [Fact]
    public void UpdateSellInAndQuality_DecreasesQualityByTwo_AfterSellDate()
    {
        var item = new Item 
        { 
            Name = "Elixir of the Mongoose", 
            SellIn = 0, 
            Quality = 5 
        };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(3, item.Quality);
    }

    [Fact]
    public void UpdateSellInAndQuality_QualityLimitedAtCustomMinQuality()
    {
        var service = new GeneralItemService(Options.Create(new QualitySettings { MinQuality = 2, MaxQuality = 40 }));
        var item = new Item
        {
            Name = "Elixir of the Mongoose",
            SellIn = 0,
            Quality = 2
        };

        service.UpdateSellInAndQuality(item);

        Assert.Equal(2, item.Quality);
    }

    [Fact]
    public void UpdateSellInAndQuality_QualityNeverGoesNegative_AfterSellDate()
    {
        var item = new Item
        {
            Name = "Elixir of the Mongoose",
            SellIn = 0,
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
        var item = new Item { Name = "Elixir of the Mongoose", SellIn = 5, Quality = 20 };

        var result = _service.UpdateSellInAndQuality(item);

        Assert.Same(item, result);
    }

    [Fact]
    public void UpdateSellInAndQuality_ThrowsNullReferenceException_WhenItemIsNull()
    {
        Assert.Throws<NullReferenceException>(() => _service.UpdateSellInAndQuality(null!));
    }
}