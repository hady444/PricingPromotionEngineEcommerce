using DAL.Models;

namespace DAL.Repository.Interface
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<Order?> GetOrderWithItemsAsync(int id);
        Task<IEnumerable<Order>> GetOrdersWithItemsByUserIdAsync(string userId);
    }
}
