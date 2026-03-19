namespace DAL.Models
{
    public class ProductViews
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Products Product { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }
        public DateTime ViewedAt { get; set; } = DateTime.Now;
    }
}
