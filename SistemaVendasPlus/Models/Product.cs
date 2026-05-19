using System.ComponentModel.DataAnnotations;

namespace SistemaVendasPlus.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public ICollection<Batch> Batches { get; set; } = new List<Batch>();

        public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    }
}
