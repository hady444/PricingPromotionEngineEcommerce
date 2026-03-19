namespace DAL.Models
{
    public class PricingLog
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Products Product { get; set; }
        
        public string UserId { get; set; }
        public User User { get; set; }

        public decimal BasePrice { get; set; }
        public decimal FinalPrice { get; set; }

        // Stores serialized JSON list of strings displaying rules/logic applied.
        public string AppliedRulesSummary { get; set; }

        public DateTime CalculatedAt { get; set; }
    }
}
