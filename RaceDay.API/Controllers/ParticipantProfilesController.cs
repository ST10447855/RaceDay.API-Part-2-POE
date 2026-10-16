using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay.API.Data;
using RaceDay.API.Models;

namespace RaceDay.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParticipantProfilesController : ControllerBase
    {
        private readonly RaceDayDbContext _context;

        public ParticipantProfilesController(RaceDayDbContext context)
        {
            _context = context;
        }

        // GET: api/ParticipantProfiles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ParticipantProfile>>> GetParticipantProfiles()
        {
            return await _context.ParticipantProfiles
                .Include(p => p.User)
                .ToListAsync();
        }

        // GET: api/ParticipantProfiles/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ParticipantProfile>> GetParticipantProfile(int id)
        {
            var profile = await _context.ParticipantProfiles
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.ProfileID == id);

            if (profile == null)
            {
                return NotFound();
            }

            return profile;
        }

        // POST: api/ParticipantProfiles
        [HttpPost]
        public async Task<ActionResult<ParticipantProfile>> PostParticipantProfile(ParticipantProfile profile)
        {
            _context.ParticipantProfiles.Add(profile);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetParticipantProfile), new { id = profile.ProfileID }, profile);
        }
    }
}