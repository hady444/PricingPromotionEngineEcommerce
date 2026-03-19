using DAL.Models;

namespace DAL.Repository.Interface
{
    public interface IProductRepository : IGenericRepository<Products>
    {
        Task<Products?> GetProductWithCategoryAsync(int id);
        Task<IEnumerable<Products>> GetProductsWithCategoryAsync();
        Task<IEnumerable<Products>> GetProductsWithCategoryAndFiltersAsync(string? categoryName, decimal? minPrice, decimal? maxPrice);
    }
}
