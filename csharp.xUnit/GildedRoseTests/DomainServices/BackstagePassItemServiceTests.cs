using GildedRose.Domain.Entities;
using GildedRose.Domain.Services;
using GildedRose.Domain.Settings;
using Microsoft.Extensions.Options;
using System;
using Xunit;

namespace GildedRoseTests.DomainServices;

public class BackstagePassItemServiceTests
{
    private readonly BackstagePassItemService _service;

    public BackstagePassItemServiceTests()
    {
        _service = new(Options.Create(new QualitySettings { MinQuality = 0, MaxQuality = 40 }));
    }

    [Fact]
    public void UpdateSellInAndQuality_DecreasesSellInByOne()
    {
        var item = new Item
        {
            Name = "Backstage passes to a TAFKAL80ETC concert",
            SellIn = 15,
            Quality = 20
        };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(14, item.SellIn);
    }

    [Fact]
    public void UpdateSellInAndQuality_IncreasesQualityByOne_MoreThan10Days()
    {
        var item = new Item
        {
            Name = "Backstage passes to a TAFKAL80ETC concert",
            SellIn = 15,
            Quality = 20
        };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(21, item.Quality);
    }


    [Fact]
    public void UpdateSellInAndQuality_IncreasesQualityByThree_7DaysOrLess()
    {
        var item = new Item
        {
            Name = "Backstage passes to a TAFKAL80ETC concert",
            SellIn = 7,
            Quality = 20
        };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(23, item.Quality);
    }

    [Fact]
    public void UpdateSellInAndQuality_IncreasesQualityByFour_2DaysOrLess()
    {
        var item = new Item
        {
            Name = "Backstage passes to a TAFKAL80ETC concert",
            SellIn = 2,
            Quality = 20
        };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(24, item.Quality);
    }

    [Fact]
    public void UpdateSellInAndQuality_QualityDropsToZero_AfterConcert()
    {
        var item = new Item
        {
            Name = "Backstage passes to a TAFKAL80ETC concert",
            SellIn = 0,
            Quality = 50
        };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(0, item.Quality);
    }

    [Fact]
    public void UpdateSellInAndQuality_QualityNeverExceeds40()
    {
        var item = new Item
        {
            Name = "Backstage passes to a TAFKAL80ETC concert",
            SellIn = 5,
            Quality = 39
        };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(40, item.Quality);
    }

    [Fact]
    public void UpdateSellInAndQuality_QualityNeverExceedsCustomMaxQuality()
    {
        var service = new BackstagePassItemService(Options.Create(new QualitySettings { MinQuality = 0, MaxQuality = 30 }));
        var item = new Item
        {
            Name = "Backstage passes to a TAFKAL80ETC concert",
            SellIn = 5,
            Quality = 29
        };

        service.UpdateSellInAndQuality(item);

        Assert.Equal(30, item.Quality);
    }

    // Verifies the method returns the same mutated instance, not a copy.
    // If ever refactored to return a new object, downstream callers relying on
    // reference equality would break.
    [Fact]
    public void UpdateSellInAndQuality_ReturnsSameItemInstance()
    {
        var item = new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 5, Quality = 20 };

        var result = _service.UpdateSellInAndQuality(item);

        Assert.Same(item, result);
    }

    [Fact]
    public void UpdateSellInAndQuality_ThrowsNullReferenceException_WhenItemIsNull()
    {
        Assert.Throws<NullReferenceException>(() => _service.UpdateSellInAndQuality(null!));
    }
}