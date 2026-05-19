namespace SistemaVendasPlus.Models
{
    public class SalesIndexViewModel
    {
        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
