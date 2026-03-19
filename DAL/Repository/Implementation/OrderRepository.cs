using DAL.Data;
using DAL.Models;
using DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repository.Implementation
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(DataContext context) : base(context) { }

        public async Task<Order?> GetOrderWithItemsAsync(int id)
        {
            return await _dbSet.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<Order>> GetOrdersWithItemsByUserIdAsync(string userId)
        {
            return await _dbSet.Include(o => o.OrderItems)
                               .Where(o => o.UserId == userId)
                               .OrderByDescending(o => o.CreatedAt)
                               .ToListAsync();
        }
    }
}
