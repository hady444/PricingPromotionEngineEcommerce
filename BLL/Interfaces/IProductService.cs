using BLL.ViewModels;

namespace BLL.Interfaces
{
    public interface IProductService
    {
        Task<ProductDetailResponseVM> GetByIdAsync(int id);
        Task<IEnumerable<ProductDetailResponseVM>> GetAllAsync(string? category, decimal? minPrice, decimal? maxPrice);
        Task UpdateAsync(int id, UpdateProductVM model);
    }
}
