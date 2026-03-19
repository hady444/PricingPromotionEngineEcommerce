using BLL.ViewModels;

namespace BLL.Interfaces
{
    public interface IOrderService
    {
        Task<OrderCreatedResponseVM> CreateAsync(CreateOrderVM model, string userId);
        Task<OrderDetailResponseVM> GetByIdAsync(int id);
        Task UpdateStatusAsync(int id, string status);
    }
}
