using DAL.Models;

namespace DAL.Repository.Interface
{
    public interface IPricingRuleRepository : IGenericRepository<PricingRule>
    {
        Task<IEnumerable<PricingRule>> GetActiveRulesWithConditionsAsync();
        Task<PricingRule?> GetRuleWithConditionsAndActionsAsync(int id);
        Task<IEnumerable<PricingRule>> GetRulesWithConditionsAndActionsAsync();
    }
}
