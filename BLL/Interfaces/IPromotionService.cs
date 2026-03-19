using BLL.ViewModels;

namespace BLL.Interfaces
{
    public interface IPromotionService
    {
        Task<int> CreateAsync(CreatePromotionVM model);
        Task AddConditionAsync(int id, AddPromotionConditionVM model);
        Task AddActionAsync(int id, AddPromotionActionVM model);
        Task<IEnumerable<PromotionResponseVM>> GetAllAsync(bool? active);
    }
}
