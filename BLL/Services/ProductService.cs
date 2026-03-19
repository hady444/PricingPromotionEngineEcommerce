using BLL.Interfaces;
using BLL.ViewModels;
using DAL.Repository.Interface;

namespace BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IPricingService _pricingService;

        public ProductService(IProductRepository productRepository, IPricingService pricingService)
        {
            _productRepository = productRepository;
            _pricingService = pricingService;
        }

        public async Task<ProductDetailResponseVM> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetProductWithCategoryAsync(id);
            if (product == null) return null;

            var priceData = await _pricingService.CalculateAsync(product.Id, "system");

            return new ProductDetailResponseVM
            {
                Id = product.Id,
                Name = product.Name,
                Category = product.Category?.Name ?? "Uncategorized",
                BasePrice = product.BasePrice,
                Inventory = product.Stock,
                FinalPrice = priceData.FinalPrice,
                AppliedRules = priceData.AppliedRules
            };
        }

        public async Task<IEnumerable<ProductDetailResponseVM>> GetAllAsync(string? category, decimal? minPrice, decimal? maxPrice)
        {
            var products = await _productRepository.GetProductsWithCategoryAndFiltersAsync(category, minPrice, maxPrice);
            var results = new List<ProductDetailResponseVM>();

            foreach (var product in products)
            {
                var priceData = await _pricingService.CalculateAsync(product.Id, "system");
                results.Add(new ProductDetailResponseVM
                {
                    Id = product.Id,
                    Name = product.Name,
                    Category = product.Category?.Name ?? "Uncategorized",
                    BasePrice = product.BasePrice,
                    Inventory = product.Stock,
                    FinalPrice = priceData.FinalPrice,
                    AppliedRules = priceData.AppliedRules
                });
            }

            return results;
        }

        public async Task UpdateAsync(int id, UpdateProductVM model)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product != null)
            {
                product.Name = model.Name;
                product.BasePrice = model.BasePrice;
                product.CategoryId = model.CategoryId;
                product.UpdatedAt = DateTime.UtcNow;
                _productRepository.Update(product);
                await _productRepository.SaveChangesAsync();
            }
        }
    }
}
