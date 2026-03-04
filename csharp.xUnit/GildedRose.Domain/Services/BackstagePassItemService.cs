using GildedRose.Domain.Entities;
using GildedRose.Domain.Interfaces;
using GildedRose.Domain.Settings;
using Microsoft.Extensions.Options;

namespace GildedRose.Domain.Services
{
    public class BackstagePassItemService(IOptions<QualitySettings> qualitySettings) : IInventoryItemService
    {
        private readonly QualitySettings _settings = qualitySettings.Value;

        public Item UpdateSellInAndQuality(Item item)
        {
            item.SellIn--;

            if (IsConcertPassed(item))
            {
                //Quality drops to 0 after the concert
                item.Quality = _settings.MinQuality;
            }
            else
            {
                int increment = GetQualityIncrement(item);
                //The Quality of an item is never more than 40 and cannot be negative. That is configurable via QualitySettings.MaxQuality and QualitySettings.MinQuality.
                item.Quality = Math.Min(item.Quality + increment, _settings.MaxQuality);
            }

            return item;
        }

        //TODO: Decide if the concert is considered passed when SellIn is 0 or less than 0.
        //For now, I will consider it passed when SellIn is 0 or less than 0.
        private bool IsConcertPassed(Item item) => item.SellIn <= 0;

        private int GetQualityIncrement(Item item)
        {
            //Quality increases by 3 when there are 7 days or less and by 4 when there are 2 days or less
            if (item.SellIn <= 2)
                return 4;

            if (item.SellIn <= 7)
                return 3;
           
            return 1;
        }
    }
}
