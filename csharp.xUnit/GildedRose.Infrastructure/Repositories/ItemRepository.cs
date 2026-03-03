using GildedRose.Domain.Entities;
using GildedRose.Domain.Interfaces;

namespace GildedRose.Infrastructure.Repositories
{
    /// <summary>
    /// Demontrates a simple in-memory repository for Items. In a real application, this would interface with a database.
    /// </summary>
    public class ItemRepository : IItemRepository<Item>
    {
        private readonly List<Item> _items;

        public ItemRepository()
        {
            // Simulate database with hardcoded items
            _items = new List<Item>
            {
                new Item { Name = "+5 Dexterity Vest", SellIn = 10, Quality = 20 },
                new Item { Name = null, SellIn = 5, Quality = 10 },
                new Item { Name = "Aged Brie", SellIn = 2, Quality = 0 },
                new Item { Name = "Elixir of the Mongoose", SellIn = 5, Quality = 7 },
                new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80 },
                new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = -1, Quality = 80 },
                new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 15, Quality = 20 },
                new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 8, Quality = 33 },
                new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 5, Quality = 39 },
                new Item { Name = "Conjured Mana Cake", SellIn = 3, Quality = 6 }
            };
        }

        public async Task<IEnumerable<Item>> GetAll() => _items;

        public async Task<Item> Update(int idx, Item entity)
        {
            _items[idx] = entity;

            return _items[idx];
        }
    }
}
