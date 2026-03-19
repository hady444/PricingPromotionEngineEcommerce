using BLL.Interfaces;
using BLL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PL.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IPricingService _pricingService;

        public ProductsController(IProductService productService, IPricingService pricingService)
        {
            _productService = productService;
            _pricingService = pricingService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            return Ok(product);
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts(
            [FromQuery] string? category,
            [FromQuery] decimal? min_price,
            [FromQuery] decimal? max_price)
        {
            var products = await _productService.GetAllAsync(category, min_price, max_price);
            return Ok(products);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductVM model)
        {
            await _productService.UpdateAsync(id, model);
            return NoContent();
        }

        [HttpGet("{id}/price")]
        public async Task<IActionResult> GetProductPrice(int id)
        {
            // Extract the user authenticated JWT if available
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
            var price = await _pricingService.CalculateAsync(id, userId);
            return Ok(price);
        }

        [HttpGet("{id}/price-history")]
        public async Task<IActionResult> GetPriceHistory(int id)
        {
            var history = await _pricingService.GetPriceHistoryAsync(id);
            return Ok(history);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id}/pricing-logs")]
        public async Task<IActionResult> GetPricingLogs(int id, [FromQuery] string? user_id)
        {
            var logs = await _pricingService.GetPricingLogsAsync(id, user_id);
            return Ok(logs);
        }
    }
}
