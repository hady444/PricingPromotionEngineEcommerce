using BLL.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            return Ok($"product id:{id}");
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryVM categoryVM)
        {
            return Created();
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok("All Products");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateCategoryVM categoryVM)
        {
            return NoContent();
        }
        [HttpDelete("id")]
        public async Task<IActionResult> Delete(int id)
        {
            return NoContent();
        }
    }
}
