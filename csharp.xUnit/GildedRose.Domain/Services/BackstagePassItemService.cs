using GildedRose.Domain.Entities;
using GildedRose.Domain.Interfaces;

namespace GildedRose.Domain.Services
{
    public class BackstagePassItemService() : IInventoryItemService
    {
        public Item UpdateSellInAndQuality(Item item)
        {
            item.SellIn--;

            if (IsConcertPassed(item))
            {
                //Quality drops to 0 after the concert
                item.Quality = 0;
            }
            else
            {
                int increment = GetQualityIncrement(item);
                //The Quality of an item is never more than 40 and cannot be negative
                item.Quality = Math.Min(item.Quality + increment, 40);
            }

            return item;
        }

        //TODO: Decide if the concert is considered passed when SellIn is 0 or less than 0.
        //For now, I will consider it passed when SellIn is 0 or less than 0.
        private bool IsConcertPassed(Item item) => item.SellIn <= 0;

        private int GetQualityIncrement(Item item)
        {
            //Quality increases by 3 when there are 7 days or less and by 4 when there are 2 days or less
            if (item.SellIn <= 7)
                return 3;

            if (item.SellIn <= 2)
                return 4;
           
            return 1;
        }
    }
}
