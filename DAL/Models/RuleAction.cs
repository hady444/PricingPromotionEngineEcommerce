using DAL.Models.Enums;

namespace DAL.Models
{
    public class RuleAction
    {
        public int Id { get; set; }
        public int RuleId { get; set; }
        public PricingRule Rule { get; set; }
        public AdjustmentType AdjustmentType { get; set; }
        public Decimal Value { get; set; }
    }
}
