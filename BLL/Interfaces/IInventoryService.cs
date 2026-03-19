using BLL.ViewModels;

namespace BLL.Interfaces
{
    public interface IInventoryService
    {
        Task UpdateAsync(int productId, UpdateInventoryVM model);
        Task<InventoryResponseVM> GetByProductIdAsync(int productId);
    }
}
