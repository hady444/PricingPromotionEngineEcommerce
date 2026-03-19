using DAL.Data;
using DAL.Models;
using DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repository.Implementation
{
    public class PricingRuleRepository : GenericRepository<PricingRule>, IPricingRuleRepository
    {
        public PricingRuleRepository(DataContext context) : base(context) { }

        public async Task<IEnumerable<PricingRule>> GetActiveRulesWithConditionsAsync()
        {
            return await _dbSet
                .Include(r => r.RuleConditions)
                .Include(r => r.RuleActions)
                .Where(r => r.IsActive)
                .OrderByDescending(r => r.Priority)
                .ToListAsync();
        }

        public async Task<PricingRule?> GetRuleWithConditionsAndActionsAsync(int id)
        {
            return await _dbSet
                .Include(r => r.RuleConditions)
                .Include(r => r.RuleActions)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<PricingRule>> GetRulesWithConditionsAndActionsAsync()
        {
            return await _dbSet
                .Include(r => r.RuleConditions)
                .Include(r => r.RuleActions)
                .ToListAsync();
        }
    }
}
