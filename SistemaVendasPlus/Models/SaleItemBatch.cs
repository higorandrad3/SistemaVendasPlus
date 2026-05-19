namespace SistemaVendasPlus.Models
{
    public class SaleItemBatch
    {
        public int SaleItemId { get; set; }

        public SaleItem SaleItem { get; set; } = null!;

        public string BatchName { get; set; } = string.Empty;

        public Batch Batch { get; set; } = null!;

        public int Quantity { get; set; }
    }
}
