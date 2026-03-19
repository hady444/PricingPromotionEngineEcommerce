using BLL.ViewModels;

namespace BLL.Interfaces
{
    public interface IPricingService
    {
        Task<ProductPriceResponseVM> CalculateAsync(int productId, string userId);
        Task<IEnumerable<PriceHistoryResponseVM>> GetPriceHistoryAsync(int productId);
        Task<IEnumerable<PricingLogResponseVM>> GetPricingLogsAsync(int productId, string? userId);
    }
}
