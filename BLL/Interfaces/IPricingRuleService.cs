using BLL.ViewModels;

namespace BLL.Interfaces
{
    public interface IPricingRuleService
    {
        Task<int> CreateAsync(CreatePricingRuleVM model);
        Task AddConditionAsync(int id, AddRuleConditionVM model);
        Task AddActionAsync(int id, AddRuleActionVM model);
    }
}
