using System.ComponentModel.DataAnnotations;

namespace BLL.ViewModels
{
    public class ProductVM
    {
        public string Name { get; set; }
        public int? CategoryId { get; set; }
        public Decimal BasePrice { get; set; }
        public int Stock { get; set; }
        public DateTime? LastStockUpdate { get; set; }

        [MaxLength(100)]
        public string Sku { get; set; }

        public string? Description { get; set; }
    }
}
