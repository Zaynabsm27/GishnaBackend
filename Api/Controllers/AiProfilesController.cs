using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AiProfilesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AiProfilesController> _logger;

        public AiProfilesController(AppDbContext context, ILogger<AiProfilesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AiProfile>>> GetAiProfiles()
        {
            try
            {
                var profiles = await _context.AiProfiles.Include(p => p.User).ToListAsync();
                return Ok(profiles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving AI profiles");
                return StatusCode(500, new { message = "Error retrieving AI profiles", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AiProfile>> GetAiProfile(Guid id)
        {
            try
            {
                var profile = await _context.AiProfiles.Include(p => p.User).FirstOrDefaultAsync(p => p.Id == id);
                if (profile == null)
                    return NotFound(new { message = "AI profile not found" });
                return Ok(profile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving AI profile {ProfileId}", id);
                return StatusCode(500, new { message = "Error retrieving AI profile", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<AiProfile>> GetAiProfileByUserId(Guid userId)
        {
            try
            {
                var profile = await _context.AiProfiles
                    .Where(p => p.UserId == userId)
                    .FirstOrDefaultAsync();
                if (profile == null)
                    return NotFound(new { message = "AI profile not found for this user" });
                return Ok(profile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving AI profile for user {UserId}", userId);
                return StatusCode(500, new { message = "Error retrieving AI profile", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<AiProfile>> CreateAiProfile([FromBody] AiProfile profile)
        {
            try
            {
                _context.AiProfiles.Add(profile);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetAiProfile), new { id = profile.Id }, profile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating AI profile");
                return StatusCode(500, new { message = "Error creating AI profile", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<AiProfile>> UpdateAiProfile(Guid id, [FromBody] AiProfile profile)
        {
            try
            {
                var existingProfile = await _context.AiProfiles.FindAsync(id);
                if (existingProfile == null)
                    return NotFound(new { message = "AI profile not found" });

                existingProfile.RiskScore = profile.RiskScore;
                existingProfile.BehaviorClass = profile.BehaviorClass;
                existingProfile.UpdatedAt = DateTime.UtcNow;

                _context.AiProfiles.Update(existingProfile);
                await _context.SaveChangesAsync();
                return Ok(existingProfile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating AI profile {ProfileId}", id);
                return StatusCode(500, new { message = "Error updating AI profile", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAiProfile(Guid id)
        {
            try
            {
                var profile = await _context.AiProfiles.FindAsync(id);
                if (profile == null)
                    return NotFound(new { message = "AI profile not found" });

                _context.AiProfiles.Remove(profile);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting AI profile {ProfileId}", id);
                return StatusCode(500, new { message = "Error deleting AI profile", error = ex.Message });
            }
        }
    }
}
