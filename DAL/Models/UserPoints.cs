using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class UserPoints
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }
        [Range(0,Double.MaxValue)]
        public int Points { get; set; }
        public DateTime EarnedAt { get; set; }
        public string? Reason { get; set; }
    }
}
