using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProjectApi.Data;
using TeamProjectApi.Models;

namespace TeamProjectApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly AppDbContext context;

        public MoviesController(AppDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetMovies(int? id)
        {
            if (id == null || id == 0)
            {
                List<Movie> firstFive = await context.Movies.OrderBy(m => m.Id).Take(5).ToListAsync();
                return Ok(firstFive);
            }

            Movie? movie = await context.Movies.FindAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            return Ok(movie);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMovie(Movie movie)
        {
            context.Movies.Add(movie);
            await context.SaveChangesAsync();
            return Ok(movie);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMovie(int id, Movie movie)
        {
            if (id != movie.Id)
            {
                return BadRequest("The id in the URL must match the id in the body.");
            }

            bool exists = await context.Movies.AnyAsync(m => m.Id == id);

            if (!exists)
            {
                return NotFound();
            }

            context.Movies.Update(movie);
            await context.SaveChangesAsync();
            return Ok(movie);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            Movie? movie = await context.Movies.FindAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            context.Movies.Remove(movie);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}