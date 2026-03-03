namespace GildedRose.Domain.Interfaces
{
    public interface IInventoryItemServiceFactory
    {
        IInventoryItemService CreateInventoryService(string itemName);
    }
}
