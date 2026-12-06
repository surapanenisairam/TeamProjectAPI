using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProjectApi.Data;
using TeamProjectApi.Models;

namespace TeamProjectApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamMembersController : ControllerBase
    {
        private readonly AppDbContext context;

        public TeamMembersController(AppDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetTeamMembers(int? id)
        {
            if (id == null || id == 0)
            {
                List<TeamMember> firstFive = await context.TeamMembers.OrderBy(t => t.Id).Take(5).ToListAsync();
                return Ok(firstFive);
            }

            TeamMember? teamMember = await context.TeamMembers.FindAsync(id);

            if (teamMember == null)
            {
                return NotFound();
            }

            return Ok(teamMember);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTeamMember(TeamMember teamMember)
        {
            context.TeamMembers.Add(teamMember);
            await context.SaveChangesAsync();
            return Ok(teamMember);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTeamMember(int id, TeamMember teamMember)
        {
            if (id != teamMember.Id)
            {
                return BadRequest("The id in the URL must match the id in the body.");
            }

            bool exists = await context.TeamMembers.AnyAsync(t => t.Id == id);

            if (!exists)
            {
                return NotFound();
            }

            context.TeamMembers.Update(teamMember);
            await context.SaveChangesAsync();
            return Ok(teamMember);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeamMember(int id)
        {
            TeamMember? teamMember = await context.TeamMembers.FindAsync(id);

            if (teamMember == null)
            {
                return NotFound();
            }

            context.TeamMembers.Remove(teamMember);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}