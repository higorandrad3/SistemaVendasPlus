using System.ComponentModel.DataAnnotations;

namespace SistemaVendasPlus.Models
{
    public class CreateBatchRequest
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime? ManufactureDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime? ExpirationDate { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
