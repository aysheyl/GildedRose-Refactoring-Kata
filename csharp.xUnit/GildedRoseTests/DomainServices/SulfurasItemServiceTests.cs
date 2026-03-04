using GildedRose.Domain.Entities;
using GildedRose.Domain.Services;
using System;
using Xunit;

namespace GildedRoseTests.DomainServices;

public class SulfurasItemServiceTests
{
    private readonly SulfurasItemService _service;

    public SulfurasItemServiceTests()
    {
        _service = new();
    }

    [Fact]
    public void UpdateSellInAndQuality_NeverChangesSellInOrQuality()
    {
        var item = new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80 };

        _service.UpdateSellInAndQuality(item);

        Assert.Equal(0, item.SellIn);
        Assert.Equal(80, item.Quality);
    }

    // Verifies the method returns the same mutated instance, not a copy.
    // If ever refactored to return a new object, downstream callers relying on
    // reference equality would break.
    [Fact]
    public void UpdateSellInAndQuality_ReturnsSameItemInstance()
    {
        var item = new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80 };

        var result = _service.UpdateSellInAndQuality(item);

        Assert.Same(item, result);
    }

    [Fact]
    public void UpdateSellInAndQuality_ThrowsNullReferenceException_WhenItemIsNull()
    {
        Assert.Throws<NullReferenceException>(() => _service.UpdateSellInAndQuality(null!));
    }
}