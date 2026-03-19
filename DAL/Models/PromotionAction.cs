namespace DAL.Models
{
    public class PromotionAction
    {
        public int Id { get; set; }
        public int PromotionId { get; set; }
        public Promotion Promotion { get; set; }
        public string ActionType { get; set; }
        public Decimal Value { get; set; }
    }
}
