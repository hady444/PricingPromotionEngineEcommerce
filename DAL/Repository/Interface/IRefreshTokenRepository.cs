using DAL.Models;

namespace DAL.Repository.Interface
{
    public interface IRefreshTokenRepository : IGenericRepository<RefreshToken>
    {
        Task<RefreshToken?> GetActiveTokenAsync(string token, string userId);
    }
}
