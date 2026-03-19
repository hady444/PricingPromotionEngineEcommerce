using BLL.Interfaces;
using BLL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BLL.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/promotions")]
    [ApiController]
    public class PromotionsController : ControllerBase
    {
        private readonly IPromotionService _promotionService;

        public PromotionsController(IPromotionService promotionService)
        {
            _promotionService = promotionService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePromotion([FromBody] CreatePromotionVM model)
        {
            var id = await _promotionService.CreateAsync(model);
            return CreatedAtAction(null, new { id = id }, null);
        }

        [HttpPost("{id}/conditions")]
        public async Task<IActionResult> AddCondition(int id, [FromBody] AddPromotionConditionVM model)
        {
            await _promotionService.AddConditionAsync(id, model);
            return Created();
        }

        [HttpPost("{id}/actions")]
        public async Task<IActionResult> AddAction(int id, [FromBody] AddPromotionActionVM model)
        {
            await _promotionService.AddActionAsync(id, model);
            return Created();
        }

        [HttpGet]
        public async Task<IActionResult> GetPromotions([FromQuery] bool? active)
        {
            var promotions = await _promotionService.GetAllAsync(active);
            return Ok(promotions);
        }
    }
}
