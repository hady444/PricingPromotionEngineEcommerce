using DAL.Data;
using DAL.Models;
using DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repository.Implementation
{
    public class ProductRepository : GenericRepository<Products>, IProductRepository
    {
        public ProductRepository(DataContext context) : base(context) { }

        public async Task<Products?> GetProductWithCategoryAsync(int id)
        {
            return await _dbSet.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Products>> GetProductsWithCategoryAsync()
        {
            return await _dbSet.Include(p => p.Category).ToListAsync();
        }

        public async Task<IEnumerable<Products>> GetProductsWithCategoryAndFiltersAsync(string? categoryName, decimal? minPrice, decimal? maxPrice)
        {
            var query = _dbSet.Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrEmpty(categoryName)) query = query.Where(p => p.Category.Name == categoryName);
            if (minPrice.HasValue) query = query.Where(p => p.BasePrice >= minPrice.Value);
            if (maxPrice.HasValue) query = query.Where(p => p.BasePrice <= maxPrice.Value);

            return await query.ToListAsync();
        }
    }
}
