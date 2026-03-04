using GildedRose.Domain.Entities;
using GildedRose.Domain.Interfaces;
using GildedRose.Domain.Settings;
using Microsoft.Extensions.Options;

namespace GildedRose.Domain.Services
{
    public class ConjuredItemService(IOptions<QualitySettings> qualitySettings) : IInventoryItemService
    {
        private readonly QualitySettings _settings = qualitySettings.Value;

        public Item UpdateSellInAndQuality(Item item)
        {
            // Modify the item in place for in-memory operations.            
            item.SellIn--;

            //"Conjured" items degrade in Quality twice as fast as normal items
            item.Quality = Math.Max(item.Quality - 2, _settings.MinQuality);

            return item;
        }
    }
}