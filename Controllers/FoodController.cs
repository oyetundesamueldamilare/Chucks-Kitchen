using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Chucks_Kitchen.Models;

namespace Chucks_Kitchen.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FoodController(AppDbContext context)
        {
            _context = context;
        }

        // 1. GET: /api/food (Browse food)
        [HttpGet]
        public async Task<IActionResult> GetMenu()
        {
            // Only return items that Mr. Chuks has marked as "Available"
            var menu = await _context.FoodItems
                                     .Where(f => f.IsAvailable)
                                     .ToListAsync();
            return Ok(menu);
        }

        // 2. POST: /api/food (Add new food - Admin Role)
        [HttpPost]
        public async Task<IActionResult> AddFoodItem(FoodItem item)
        {
            // Edge Case: Don't allow negative prices
            if (item.Price <= 0)
            {
                return BadRequest("Price must be greater than zero.");
            }

            _context.FoodItems.Add(item);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Food item added successfully!", ItemId = item.Id });
        }
    }
}