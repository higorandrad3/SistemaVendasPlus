using System.ComponentModel.DataAnnotations;

namespace SistemaVendasPlus.Models
{
    public class Batch
    {
        [Key]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public DateTime? ManufactureDate { get; set; }

        [Required]
        public DateTime ExpirationDate { get; set; }

        public int Quantity { get; set; }

        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;

        public ICollection<SaleItemBatch> SaleItemBatches { get; set; } = new List<SaleItemBatch>();
    }
}
