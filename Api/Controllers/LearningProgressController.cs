using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LearningProgressController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LearningProgressController> _logger;

        public LearningProgressController(AppDbContext context, ILogger<LearningProgressController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LearningProgress>>> GetLearningProgresses()
        {
            try
            {
                var progresses = await _context.LearningProgresses.Include(p => p.User).Include(p => p.Module).ToListAsync();
                return Ok(progresses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving learning progresses");
                return StatusCode(500, new { message = "Error retrieving learning progresses", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LearningProgress>> GetLearningProgress(Guid id)
        {
            try
            {
                var progress = await _context.LearningProgresses.Include(p => p.User).Include(p => p.Module).FirstOrDefaultAsync(p => p.Id == id);
                if (progress == null)
                    return NotFound(new { message = "Learning progress not found" });
                return Ok(progress);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving learning progress {ProgressId}", id);
                return StatusCode(500, new { message = "Error retrieving learning progress", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<LearningProgress>>> GetLearningProgressesByUserId(Guid userId)
        {
            try
            {
                var progresses = await _context.LearningProgresses
                    .Where(p => p.UserId == userId)
                    .Include(p => p.Module)
                    .ToListAsync();
                return Ok(progresses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving learning progresses for user {UserId}", userId);
                return StatusCode(500, new { message = "Error retrieving learning progresses", error = ex.Message });
            }
        }

        [HttpGet("module/{moduleId}")]
        public async Task<ActionResult<IEnumerable<LearningProgress>>> GetLearningProgressesByModuleId(Guid moduleId)
        {
            try
            {
                var progresses = await _context.LearningProgresses
                    .Where(p => p.ModuleId == moduleId)
                    .Include(p => p.User)
                    .ToListAsync();
                return Ok(progresses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving learning progresses for module {ModuleId}", moduleId);
                return StatusCode(500, new { message = "Error retrieving learning progresses", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<LearningProgress>> CreateLearningProgress([FromBody] LearningProgress progress)
        {
            try
            {
                _context.LearningProgresses.Add(progress);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetLearningProgress), new { id = progress.Id }, progress);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating learning progress");
                return StatusCode(500, new { message = "Error creating learning progress", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<LearningProgress>> UpdateLearningProgress(Guid id, [FromBody] LearningProgress progress)
        {
            try
            {
                var existingProgress = await _context.LearningProgresses.FindAsync(id);
                if (existingProgress == null)
                    return NotFound(new { message = "Learning progress not found" });

                existingProgress.Progress = progress.Progress;
                existingProgress.Completed = progress.Completed;
                existingProgress.UpdatedAt = DateTime.UtcNow;

                _context.LearningProgresses.Update(existingProgress);
                await _context.SaveChangesAsync();
                return Ok(existingProgress);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating learning progress {ProgressId}", id);
                return StatusCode(500, new { message = "Error updating learning progress", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteLearningProgress(Guid id)
        {
            try
            {
                var progress = await _context.LearningProgresses.FindAsync(id);
                if (progress == null)
                    return NotFound(new { message = "Learning progress not found" });

                _context.LearningProgresses.Remove(progress);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting learning progress {ProgressId}", id);
                return StatusCode(500, new { message = "Error deleting learning progress", error = ex.Message });
            }
        }
    }
}
