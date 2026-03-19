namespace BLL.ViewModels
{
    // ── Response DTOs ─────────────────────────────────────────────────────────

    public class ProductDetailResponseVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal BasePrice { get; set; }
        public int Inventory { get; set; }
        public decimal FinalPrice { get; set; }
        public List<string> AppliedRules { get; set; }
    }

    public class ProductPriceResponseVM
    {
        public int ProductId { get; set; }
        public string UserId { get; set; }
        public decimal BasePrice { get; set; }
        public List<string> AppliedRules { get; set; }
        public decimal FinalPrice { get; set; }
    }

    public class PriceHistoryResponseVM
    {
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public string AppliedRule { get; set; }
        public DateTime ChangedAt { get; set; }
    }

    public class PricingLogResponseVM
    {
        public string UserId { get; set; }
        public int ProductId { get; set; }
        public decimal FinalPrice { get; set; }
        public List<string> AppliedRules { get; set; }
        public DateTime CalculatedAt { get; set; }
    }

    // ── Request DTOs ──────────────────────────────────────────────────────────

    public class UpdateProductVM
    {
        public string Name { get; set; }
        public decimal BasePrice { get; set; }
        public int CategoryId { get; set; }
    }
}
