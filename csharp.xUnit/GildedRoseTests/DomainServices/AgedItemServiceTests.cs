using GildedRose.Domain.Entities;
using GildedRose.Domain.Services;
using GildedRose.Domain.Settings;
using Microsoft.Extensions.Options;
using System;
using Xunit;

namespace GildedRoseTests.DomainServices;

public class AgedItemServiceTests
{
    private readonly AgedItemService _service;

    public AgedItemServiceTests()
    {
        _service = new(Options.Create(new QualitySettings { MinQuality = 0, MaxQuality = 40 }));
    }

    [Fact]
    public void UpdateSellInAndQuality_DecreasesSellInByOne()
    {
        var item = new Item 
        { 
            Name = "Aged Brie", 
            SellIn = 10, 
            Quality = 20 
        };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(9, item.SellIn);
    }

    [Fact]
    public void UpdateSellInAndQuality_IncreasesQualityByOne()
    {
        var item = new Item
        {
            Name = "Aged Brie",
            SellIn = 10,
            Quality = 20
        };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(21, item.Quality);
    }

    [Fact]
    public void UpdateSellInAndQuality_QualityNeverExceeds40()
    {
        var item = new Item
        {
            Name = "Aged Brie",
            SellIn = 10,
            Quality = 40
        };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(40, item.Quality);
    }

    [Fact]
    public void UpdateSellInAndQuality_IncreasesQualityByOne_OnSellDate()
    {
        var item = new Item { Name = "Aged Brie", SellIn = 0, Quality = 20 };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(21, item.Quality);
    }

    [Fact]
    public void UpdateSellInAndQuality_ThrowsNullReferenceException_WhenItemIsNull()
    {
        Assert.Throws<NullReferenceException>(() => _service.UpdateSellInAndQuality(null!));
    }

    [Fact]
    public void UpdateSellInAndQuality_IncrementsFromNegativeQuality_WhenQualityIsCorrupted()
    {
        var item = new Item { Name = "Aged Brie", SellIn = 5, Quality = -1 };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(0, item.Quality);
    }

    // SellIn already negative — verifies it keeps decrementing
    [Fact]
    public void UpdateSellInAndQuality_ContinuesDecrementingSellIn_WhenAlreadyNegative()
    {
        var item = new Item { Name = "Aged Brie", SellIn = -1, Quality = 20 };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(-2, item.SellIn);
    }

    // Verifies the method returns the same mutated instance, not a copy.
    // If ever refactored to return a new object, downstream callers relying on
    // reference equality would break.
    [Fact]
    public void UpdateSellInAndQuality_ReturnsSameItemInstance()
    {
        var item = new Item { Name = "Aged Brie", SellIn = 5, Quality = 20 };

        var result = _service.UpdateSellInAndQuality(item);

        Assert.Same(item, result);
    }

    // MaxQuality configured to 0 — quality should be clamped to 0 and never increment.
    [Fact]
    public void UpdateSellInAndQuality_RespectsCustomMaxQuality_WhenConfiguredToZero()
    {
        var service = new AgedItemService(
            Options.Create(new QualitySettings { MinQuality = 0, MaxQuality = 0 }));

        var item = new Item { Name = "Aged Brie", SellIn = 5, Quality = 0 };

        service.UpdateSellInAndQuality(item);

        Assert.Equal(0, item.Quality);
    }

    // MaxQuality configured higher than the default 40 — verifies quality can increment
    // past 40 when the cap is raised, proving no hardcoded 40 remains in the service.
    [Fact]
    public void UpdateSellInAndQuality_RespectsCustomMaxQuality_WhenConfiguredHigher()
    {
        var service = new AgedItemService(
            Options.Create(new QualitySettings { MinQuality = 0, MaxQuality = 50 }));

        var item = new Item { Name = "Aged Brie", SellIn = 5, Quality = 49 };

        service.UpdateSellInAndQuality(item);

        Assert.Equal(50, item.Quality);
    }
}