namespace DAL.Models
{
    public class PricingRule
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Priority { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ICollection<RuleAction> RuleActions { get; set; }
        public ICollection<RuleCondition> RuleConditions { get; set; }
        public ICollection<PriceHistory> PricingHistory { get; set; }
    }
}
