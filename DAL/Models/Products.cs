using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class Products
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public Decimal BasePrice { get; set; }
        public int Stock { get; set; }
        public DateTime? LastStockUpdate { get; set; }
        [MaxLength(100)]
        public string Sku { get; set; } // to make it with fluentApi
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public ICollection<ProductViews> ProductViewsHistory { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }
        public ICollection<PriceHistory> ProductPriceHistory { get; set; }
        public ICollection<PromotionProduct> PromotionProducts { get; set; }

    }
}