namespace BLL.ViewModels
{
    // ── Request DTOs ──────────────────────────────────────────────────────────

    public class CreatePromotionVM
    {
        public string Name { get; set; }
        public int TypeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Priority { get; set; }
        public bool IsActive { get; set; }
    }

    public class AddPromotionConditionVM
    {
        public string Field { get; set; }
        public string Operator { get; set; }
        public string Value { get; set; }
    }

    public class AddPromotionActionVM
    {
        public string ActionType { get; set; }
        public decimal Value { get; set; }
    }

    // ── Response DTOs ─────────────────────────────────────────────────────────

    public class PromotionResponseVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public List<string> AppliedConditions { get; set; }
        public List<string> AppliedActions { get; set; }
    }
}
