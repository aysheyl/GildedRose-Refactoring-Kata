using GildedRose.Domain.Entities;
using GildedRose.Domain.Interfaces;
using GildedRose.Domain.Settings;
using Microsoft.Extensions.Options;

namespace GildedRose.Domain.Services
{
    public class AgedItemService(IOptions<QualitySettings> qualitySettings) : IInventoryItemService
    {
        private readonly QualitySettings _settings = qualitySettings.Value;

        public Item UpdateSellInAndQuality(Item item)
        {
            item.SellIn--;

            //The Quality of an item is never more than 40. That is configurable via QualitySettings.MaxQuality.
            item.Quality = Math.Min(item.Quality + 1, _settings.MaxQuality);

            return item;
        }
    }
}