using GildedRose.Domain.Entities;
using GildedRose.Domain.Interfaces;

namespace GildedRose.Domain.Services
{
    public class SulfurasItemService() : IInventoryItemService
    {
        public Item UpdateSellInAndQuality(Item item)
        {            
            //Since Sulfuras is a legendary item, its quality does not change and it never has to be sold
            item.SellIn = item.SellIn;
            item.Quality = item.Quality;

            return item;
        }
    }
}
