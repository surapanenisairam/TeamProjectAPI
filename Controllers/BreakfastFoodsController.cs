using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProjectApi.Data;
using TeamProjectApi.Models;

namespace TeamProjectApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BreakfastFoodsController : ControllerBase
    {
        private readonly AppDbContext context;

        public BreakfastFoodsController(AppDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetBreakfastFoods(int? id)
        {
            if (id == null || id == 0)
            {
                List<BreakfastFood> firstFive = await context.BreakfastFoods.OrderBy(b => b.Id).Take(5).ToListAsync();
                return Ok(firstFive);
            }

            BreakfastFood? breakfastFood = await context.BreakfastFoods.FindAsync(id);

            if (breakfastFood == null)
            {
                return NotFound();
            }

            return Ok(breakfastFood);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBreakfastFood(BreakfastFood breakfastFood)
        {
            context.BreakfastFoods.Add(breakfastFood);
            await context.SaveChangesAsync();
            return Ok(breakfastFood);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBreakfastFood(int id, BreakfastFood breakfastFood)
        {
            if (id != breakfastFood.Id)
            {
                return BadRequest("The id in the URL must match the id in the body.");
            }

            bool exists = await context.BreakfastFoods.AnyAsync(b => b.Id == id);

            if (!exists)
            {
                return NotFound();
            }

            context.BreakfastFoods.Update(breakfastFood);
            await context.SaveChangesAsync();
            return Ok(breakfastFood);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBreakfastFood(int id)
        {
            BreakfastFood? breakfastFood = await context.BreakfastFoods.FindAsync(id);

            if (breakfastFood == null)
            {
                return NotFound();
            }

            context.BreakfastFoods.Remove(breakfastFood);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}