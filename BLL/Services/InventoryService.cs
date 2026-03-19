using BLL.Interfaces;
using BLL.ViewModels;
using DAL.Models;
using DAL.Repository.Interface;

namespace BLL.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IProductRepository _productRepository;

        public InventoryService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task UpdateAsync(int productId, UpdateInventoryVM model)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product != null)
            {
                product.Stock = model.Stock;
                product.LastStockUpdate = DateTime.UtcNow;
                _productRepository.Update(product);
                await _productRepository.SaveChangesAsync();
            }
        }

        public async Task<InventoryResponseVM> GetByProductIdAsync(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null) return null;

            return new InventoryResponseVM
            {
                ProductId = product.Id,
                Stock = product.Stock,
                Warehouse = "Main Warehouse" // Future expansion
            };
        }
    }
}
