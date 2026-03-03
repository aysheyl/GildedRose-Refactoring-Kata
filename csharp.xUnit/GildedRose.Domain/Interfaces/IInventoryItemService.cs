using GildedRose.Domain.Entities;

namespace GildedRose.Domain.Interfaces
{
    public interface IInventoryItemService
    {
        Item UpdateSellInAndQuality(Item item);
    }
}
