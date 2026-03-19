namespace DAL.Models
{
    public class PriceHistory
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Products Product { get; set; }
        public Decimal OldPrice { get; set; }
        public Decimal NewPrice { get; set; }
        public int? PricingRuleId { get; set; }
        public PricingRule AppliedRule { get; set; }
        public DateTime ChangeAt { get; set; }
    }
}
