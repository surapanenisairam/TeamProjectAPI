using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProjectApi.Data;
using TeamProjectApi.Models;

namespace TeamProjectApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HobbiesController : ControllerBase
    {
        private readonly AppDbContext context;

        public HobbiesController(AppDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetHobbies(int? id)
        {
            if (id == null || id == 0)
            {
                List<Hobby> firstFive = await context.Hobbies.OrderBy(h => h.Id).Take(5).ToListAsync();
                return Ok(firstFive);
            }

            Hobby? hobby = await context.Hobbies.FindAsync(id);

            if (hobby == null)
            {
                return NotFound();
            }

            return Ok(hobby);
        }

        [HttpPost]
        public async Task<IActionResult> CreateHobby(Hobby hobby)
        {
            context.Hobbies.Add(hobby);
            await context.SaveChangesAsync();
            return Ok(hobby);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHobby(int id, Hobby hobby)
        {
            if (id != hobby.Id)
            {
                return BadRequest("The id in the URL must match the id in the body.");
            }

            bool exists = await context.Hobbies.AnyAsync(h => h.Id == id);

            if (!exists)
            {
                return NotFound();
            }

            context.Hobbies.Update(hobby);
            await context.SaveChangesAsync();
            return Ok(hobby);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHobby(int id)
        {
            Hobby? hobby = await context.Hobbies.FindAsync(id);

            if (hobby == null)
            {
                return NotFound();
            }

            context.Hobbies.Remove(hobby);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}