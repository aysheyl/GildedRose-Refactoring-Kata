using GildedRose.Domain.Entities;
using GildedRose.Domain.Interfaces;
using GildedRose.Domain.Settings;
using Microsoft.Extensions.Options;

namespace GildedRose.Domain.Services
{
    public class GeneralItemService(IOptions<QualitySettings> qualitySettings) : IInventoryItemService
    {
        private readonly QualitySettings _settings = qualitySettings.Value;

        public Item UpdateSellInAndQuality(Item item)
        {
            item.SellIn--;

            //Once the sell by date has passed, Quality degrades twice as fast
            int degradeRate = item.SellIn < 0 ? 2 : 1;
            item.Quality = Math.Max(item.Quality - degradeRate, _settings.MinQuality);

            return item;
        }
    }
}