using Gildedrose.Application.DTOs;
using Gildedrose.Application.Interfaces;
using GildedRose.Domain.Entities;
using GildedRose.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Gildedrose.Application.Services
{
    /// <summary>
    /// UpdateInventoryService is responsible for orchestrating the inventory update process. 
    /// It retrieves all items from the repository, determines the appropriate update logic based on the item name using the service factory, 
    /// and applies the updates to each item.
    /// </summary>
    public class UpdateInventoryService(
        IItemRepository<Item> repository,
        IInventoryItemServiceFactory serviceFactory,
        ILogger<UpdateInventoryService> logger) : IUpdateInventoryService
    {
        public async Task<List<InventoryUpdateResultDto>> UpdateInventoryAsync()
        {
            logger.LogInformation("Starting inventory update.");

            var items = await repository.GetAll();
            var results = new List<InventoryUpdateResultDto>();
            var errorCount = 0;

            foreach (var item in items)
            {                
                try
                {
                    if (string.IsNullOrWhiteSpace(item.Name))
                    {
                        logger.LogWarning("Skipping item with missing name. SellIn: {SellIn}, Quality: {Quality}.", item.SellIn, item.Quality);
                        continue;
                    }

                    var originalSellIn = item.SellIn;
                    var originalQuality = item.Quality;

                    var service = serviceFactory.CreateInventoryService(item.Name);
                    var updated = service.UpdateSellInAndQuality(item);

                    results.Add(new InventoryUpdateResultDto
                    {
                        Name = item.Name,
                        SellInOriginal = originalSellIn,
                        QualityOriginal = originalQuality,
                        SellInUpdated = updated.SellIn,
                        QualityUpdated = updated.Quality
                    });
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error updating item '{ItemName}'.", item.Name);
                }
            }

            logger.LogInformation("Inventory update complete. {Count} items processed.", results.Count);
            return results;
        }
    }
}
