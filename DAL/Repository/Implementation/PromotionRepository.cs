using DAL.Data;
using DAL.Models;
using DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repository.Implementation
{
    public class PromotionRepository : GenericRepository<Promotion>, IPromotionRepository
    {
        public PromotionRepository(DataContext context) : base(context) { }

        public async Task<IEnumerable<Promotion>> GetActivePromotionsWithConditionsAsync()
        {
            return await _dbSet
                .Include(p => p.PromotionCondition)
                .Include(p => p.PromotionActions)
                .Where(p => p.IsActive && p.StartDate <= DateTime.UtcNow && p.EndDate >= DateTime.UtcNow)
                .OrderByDescending(p => p.Priority)
                .ToListAsync();
        }

        public async Task<Promotion?> GetPromotionWithConditionsAndActionsAsync(int id)
        {
            return await _dbSet
                .Include(p => p.PromotionCondition)
                .Include(p => p.PromotionActions)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Promotion>> GetPromotionsWithConditionsAndActionsAsync()
        {
            return await _dbSet
                .Include(p => p.PromotionCondition)
                .Include(p => p.PromotionActions)
                .ToListAsync();
        }
    }
}
