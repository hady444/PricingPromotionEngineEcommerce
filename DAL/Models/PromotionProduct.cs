namespace DAL.Models
{
    public class PromotionProduct
    {
        public int ProductId { get; set; }
        public Products Product { get; set; }
        public int PromotionId { get; set; }
        public Promotion Promotion { get; set; }
    }
}
