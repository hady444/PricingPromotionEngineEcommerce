namespace BLL.ViewModels
{
    // ── Request DTOs ──────────────────────────────────────────────────────────

    public class CreatePricingRuleVM
    {
        public string Name { get; set; }
        public int Priority { get; set; }
        public bool IsActive { get; set; }
    }

    public class AddRuleConditionVM
    {
        public string Field { get; set; }
        public string Operator { get; set; }
        public string Value { get; set; }
    }

    public class AddRuleActionVM
    {
        public string AdjustmentType { get; set; }
        public decimal Value { get; set; }
    }
}
