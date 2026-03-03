using GildedRose.Domain.Entities;
using GildedRose.Domain.Interfaces;

namespace GildedRose.Domain.Services
{
    public class AgedItemService() : IInventoryItemService
    {
        public Item UpdateSellInAndQuality(Item item)
        {            
            item.SellIn--;

            //The Quality of an item is never more than 40
            item.Quality = Math.Min(item.Quality + 1, 40);

            return item;    

            //TODO: Decide if the quality of "Aged Brie" increases by 2 after the sell by date has passed.
            //For now, I will keep it increasing by 1. It depends on the business logic.
        }
    }
}