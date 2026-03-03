using Gildedrose.Application.DTOs;

namespace Gildedrose.Application.Interfaces
{
    public interface IUpdateInventoryService
    {
        Task<List<InventoryUpdateResultDto>> UpdateInventoryAsync();
    }
}
