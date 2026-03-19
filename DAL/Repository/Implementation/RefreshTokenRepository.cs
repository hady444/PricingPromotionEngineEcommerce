using DAL.Data;
using DAL.Models;
using DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repository.Implementation
{
    public class RefreshTokenRepository : GenericRepository<RefreshToken>, IRefreshTokenRepository
    {
        public RefreshTokenRepository(DataContext context) : base(context) { }

        public async Task<RefreshToken?> GetActiveTokenAsync(string token, string userId)
        {
            return await _dbSet.FirstOrDefaultAsync(r => r.Token == token && r.UserId == userId);
        }
    }
}
