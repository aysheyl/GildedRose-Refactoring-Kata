using GildedRose.Domain.Entities;
using GildedRose.Domain.Interfaces;

namespace GildedRose.Domain.Services
{
    public class ConjuredItemService() : IInventoryItemService
    {
        public Item UpdateSellInAndQuality(Item item)
        {
            // Modify the item in place for in-memory operations.            
            item.SellIn--;

            //"Conjured" items degrade in Quality twice as fast as normal items
            item.Quality = Math.Max(item.Quality - 2, 0);

            return item;
        }
    }
}