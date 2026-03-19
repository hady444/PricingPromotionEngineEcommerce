using DAL.Models;

namespace DAL.Repository.Interface
{
    public interface IPromotionRepository : IGenericRepository<Promotion>
    {
        Task<IEnumerable<Promotion>> GetActivePromotionsWithConditionsAsync();
        Task<Promotion?> GetPromotionWithConditionsAndActionsAsync(int id);
        Task<IEnumerable<Promotion>> GetPromotionsWithConditionsAndActionsAsync();
    }
}
