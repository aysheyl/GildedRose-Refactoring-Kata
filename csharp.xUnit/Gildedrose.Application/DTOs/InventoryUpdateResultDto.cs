namespace Gildedrose.Application.DTOs
{
    public class InventoryUpdateResultDto
    {
        public string Name { get; set; }
        public int SellInOriginal { get; set; }
        public int QualityOriginal { get; set; }
        public int SellInUpdated { get; set; }
        public int QualityUpdated { get; set; }
    }
}
