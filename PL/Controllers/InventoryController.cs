using BLL.Interfaces;
using BLL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BLL.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/inventory")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpPut("{product_id}")]
        public async Task<IActionResult> UpdateInventory(int product_id, [FromBody] UpdateInventoryVM model)
        {
            await _inventoryService.UpdateAsync(product_id, model);
            return NoContent();
        }

        [HttpGet("{product_id}")]
        public async Task<IActionResult> GetInventory(int product_id)
        {
            var inventory = await _inventoryService.GetByProductIdAsync(product_id);
            return Ok(inventory);
        }
    }
}
