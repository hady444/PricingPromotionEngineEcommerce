namespace DAL.Models
{
    public class Promotion
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public PromotionType TypeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public int Priority { get; set; }   // Higher First
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatetAt { get; set; }
        public ICollection<PromotionAction> PromotionActions { get; set; }
        public ICollection<PromotionCondition> PromotionCondition { get; set; }
        public ICollection<PromotionProduct> PromotionProducts { get; set; }

    }
}
