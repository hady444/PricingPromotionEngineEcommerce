using BLL.Interfaces;
using BLL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BLL.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/pricing-rules")]
    [ApiController]
    public class PricingRulesController : ControllerBase
    {
        private readonly IPricingRuleService _pricingRuleService;

        public PricingRulesController(IPricingRuleService pricingRuleService)
        {
            _pricingRuleService = pricingRuleService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePricingRule([FromBody] CreatePricingRuleVM model)
        {
            var id = await _pricingRuleService.CreateAsync(model);
            return CreatedAtAction(null, new { id = id }, null);
        }

        [HttpPost("{id}/conditions")]
        public async Task<IActionResult> AddCondition(int id, [FromBody] AddRuleConditionVM model)
        {
            await _pricingRuleService.AddConditionAsync(id, model);
            return Created();
        }

        [HttpPost("{id}/actions")]
        public async Task<IActionResult> AddAction(int id, [FromBody] AddRuleActionVM model)
        {
            await _pricingRuleService.AddActionAsync(id, model);
            return Created();
        }
    }
}
