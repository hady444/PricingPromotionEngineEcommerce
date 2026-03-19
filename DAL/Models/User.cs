

using DAL.Models.Enums;
using Microsoft.AspNetCore.Identity;

namespace DAL.Models
{
    public class User: IdentityUser
    {
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? Updated_at { get; set; }
        public UserStatus Status { get; set; } = UserStatus.Inactive;
        public ICollection<UserPoints> PointsHistory { get; set; }
        public int TotalPoints { get; set; }

        public DateTime? PointsUpdatedAt { get; set; }
        public List<RefreshToken> RefreshTokens { get; set; }
    }
}
