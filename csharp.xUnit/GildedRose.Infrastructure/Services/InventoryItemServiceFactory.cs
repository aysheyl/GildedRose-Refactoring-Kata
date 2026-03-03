using GildedRose.Domain.Interfaces;
using GildedRose.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GildedRose.Infrastructure.Services
{
    public class InventoryItemServiceFactory(
        IServiceProvider serviceProvider) : IInventoryItemServiceFactory
    {
        /// <summary>
        /// Creates an instance of IInventoryService based on the item name.
        /// </summary>
        /// <param name="itemName"></param>
        /// <returns></returns>
        public IInventoryItemService CreateInventoryService(string itemName)
        {
            switch (itemName)
            {
                case "Aged Brie":
                    return serviceProvider.GetRequiredService<AgedItemService>();
                case "Sulfuras, Hand of Ragnaros":
                    return serviceProvider.GetRequiredService<SulfurasItemService>();
                case "Backstage passes to a TAFKAL80ETC concert":
                    return serviceProvider.GetRequiredService<BackstagePassItemService>();
                case "Conjured Mana Cake":
                    return serviceProvider.GetRequiredService<ConjuredItemService>();
                default:
                    return serviceProvider.GetRequiredService<GeneralItemService>();
            }
        }
    }
}
