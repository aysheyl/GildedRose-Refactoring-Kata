using GildedRose.Domain.Entities;
using GildedRose.Domain.Interfaces;

namespace GildedRose.Domain.Services
{
    public class GeneralItemService() : IInventoryItemService
    {
        public Item UpdateSellInAndQuality(Item item)
        {
            item.SellIn--;

            //Once the sell by date has passed, Quality degrades twice as fast
            int degradeRate = item.SellIn < 0 ? 2 : 1;
            item.Quality = Math.Max(item.Quality - degradeRate, 0);

            return item;
        }
    }
}