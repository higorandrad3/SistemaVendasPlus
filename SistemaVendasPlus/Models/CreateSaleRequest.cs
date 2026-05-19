using System.ComponentModel.DataAnnotations;

namespace SistemaVendasPlus.Models
{
    public class CreateSaleRequest
    {
        [Required]
        [MinLength(1)]
        public ICollection<CreateSaleItemRequest> Items { get; set; } = new List<CreateSaleItemRequest>();
    }

    public class CreateSaleItemRequest
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        [Required]
        [MinLength(1)]
        public ICollection<CreateSaleItemBatchRequest> Batches { get; set; } = new List<CreateSaleItemBatchRequest>();
    }

    public class CreateSaleItemBatchRequest
    {
        [Required]
        [StringLength(100)]
        public string BatchName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
