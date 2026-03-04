using Gildedrose.Application.Services;
using GildedRose.Domain.Entities;
using GildedRose.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace GildedRoseTests.ApplicationServices;

public class UpdateInventoryServiceTests
{
    private readonly Mock<IItemRepository<Item>> _mockRepository;
    private readonly Mock<IInventoryItemServiceFactory> _mockFactory;
    private readonly Mock<IInventoryItemService> _mockItemService;
    private readonly Mock<ILogger<UpdateInventoryService>> _mockLogger;
    private readonly UpdateInventoryService _updateInventoryService;

    public UpdateInventoryServiceTests()
    {
        _mockRepository = new();
        _mockFactory = new();
        _mockItemService = new();
        _mockLogger = new();

        _mockItemService
            .Setup(s => s.UpdateSellInAndQuality(It.IsAny<Item>()))
            .Returns<Item>(i => i);

        _mockFactory
            .Setup(f => f.CreateInventoryService(It.IsAny<string>()))
            .Returns(_mockItemService.Object);

        _updateInventoryService = new(_mockRepository.Object, _mockFactory.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task UpdateInventoryAsync_ReturnsResultsForAllItems()
    {
        SetupItems(new List<Item>
        {
            new() { Name = "Aged Brie", SellIn = 2, Quality = 0 },
            new() { Name = "Elixir", SellIn = 5, Quality = 7 }
        });

        var results = await _updateInventoryService.UpdateInventoryAsync();

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public async Task UpdateInventoryAsync_ReturnsEmptyList_WhenNoItems()
    {
        SetupItems(new List<Item>());

        var results = await _updateInventoryService.UpdateInventoryAsync();

        Assert.Empty(results);
    }

    [Fact]
    public async Task UpdateInventoryAsync_CallsFactoryOnce_PerItem()
    {
        SetupItems(new List<Item>
        {
            new() { Name = "Aged Brie", SellIn = 2, Quality = 0 },
            new() { Name = "Elixir", SellIn = 5, Quality = 7 }
        });

        await _updateInventoryService.UpdateInventoryAsync();

        _mockFactory.Verify(f => f.CreateInventoryService(It.IsAny<string>()), Times.Exactly(2));
    }

    [Fact]
    public async Task UpdateInventoryAsync_CallsFactoryWithCorrectItemName()
    {
        SetupItems(new List<Item>
        {
            new() { Name = "Aged Brie", SellIn = 2, Quality = 0 }
        });

        await _updateInventoryService.UpdateInventoryAsync();

        _mockFactory.Verify(f => f.CreateInventoryService("Aged Brie"), Times.Once);
    }

    [Fact]
    public async Task UpdateInventoryAsync_CapturesOriginalValues_BeforeMutation()
    {
        SetupItems(new List<Item>
        {
            new() { Name = "Elixir", SellIn = 5, Quality = 7 }
        });

        // Override to simulate a inventory update
        _mockItemService
            .Setup(s => s.UpdateSellInAndQuality(It.IsAny<Item>()))
            .Returns<Item>(i => { i.SellIn--; i.Quality--; return i; });

        var results = await _updateInventoryService.UpdateInventoryAsync();

        Assert.Equal(5, results[0].SellInOriginal);
        Assert.Equal(7, results[0].QualityOriginal);
        Assert.Equal(4, results[0].SellInUpdated);
        Assert.Equal(6, results[0].QualityUpdated);
    }

    [Fact]
    public async Task UpdateInventoryAsync_SkipsItem_WhenNameIsNullOrWhitespace()
    {
        SetupItems(new List<Item>
        {
            new() { Name = "", SellIn = 5, Quality = 7 }
        });

        var results = await _updateInventoryService.UpdateInventoryAsync();

        Assert.Empty(results);
    }

    [Fact]
    public async Task UpdateInventoryAsync_ProcessesItem_WhenQualityIsOutOfNormalRange()
    {
        SetupItems(new List<Item>
        {
            new() { Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80 }
        });

        var results = await _updateInventoryService.UpdateInventoryAsync();

        Assert.Single(results);
        Assert.Equal(80, results[0].QualityOriginal);
    }

    [Fact]
    public async Task UpdateInventoryAsync_ContinuesProcessing_WhenOneItemThrows()
    {
        SetupItems(new List<Item>
        {
            new() { Name = "Bad Item", SellIn = 5, Quality = 7 },
            new() { Name = "Good Item", SellIn = 5, Quality = 7 }
        });

        _mockFactory
            .Setup(f => f.CreateInventoryService("Bad Item"))
            .Throws<Exception>();

        var results = await _updateInventoryService.UpdateInventoryAsync();

        Assert.Single(results);
        Assert.Equal("Good Item", results[0].Name);
    }

    private void SetupItems(List<Item> items) =>
        _mockRepository.Setup(r => r.GetAll()).ReturnsAsync(items);
}