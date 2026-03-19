using DAL.Data;
using DAL.Models;
using DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repository.Implementation
{
    public class PricingLogRepository : GenericRepository<PricingLog>, IPricingLogRepository
    {
        public PricingLogRepository(DataContext context) : base(context) { }

        public async Task<IEnumerable<PricingLog>> GetLogsByProductIdAsync(int productId, string? userId)
        {
            var query = _dbSet.Where(p => p.ProductId == productId).AsQueryable();

            if (!string.IsNullOrEmpty(userId))
            {
                query = query.Where(p => p.UserId == userId);
            }

            return await query.OrderByDescending(p => p.CalculatedAt).ToListAsync();
        }
    }
}
