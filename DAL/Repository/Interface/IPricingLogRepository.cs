using DAL.Models;

namespace DAL.Repository.Interface
{
    public interface IPricingLogRepository : IGenericRepository<PricingLog>
    {
        Task<IEnumerable<PricingLog>> GetLogsByProductIdAsync(int productId, string? userId);
    }
}
