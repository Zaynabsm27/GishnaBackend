using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecommendationLogsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RecommendationLogsController> _logger;

        public RecommendationLogsController(AppDbContext context, ILogger<RecommendationLogsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecommendationLog>>> GetRecommendationLogs()
        {
            try
            {
                var logs = await _context.RecommendationLogs.Include(l => l.Recommendation).ToListAsync();
                return Ok(logs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recommendation logs");
                return StatusCode(500, new { message = "Error retrieving recommendation logs", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RecommendationLog>> GetRecommendationLog(Guid id)
        {
            try
            {
                var log = await _context.RecommendationLogs.Include(l => l.Recommendation).FirstOrDefaultAsync(l => l.Id == id);
                if (log == null)
                    return NotFound(new { message = "Recommendation log not found" });
                return Ok(log);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recommendation log {LogId}", id);
                return StatusCode(500, new { message = "Error retrieving recommendation log", error = ex.Message });
            }
        }

        [HttpGet("recommendation/{recommendationId}")]
        public async Task<ActionResult<IEnumerable<RecommendationLog>>> GetLogsByRecommendationId(Guid recommendationId)
        {
            try
            {
                var logs = await _context.RecommendationLogs
                    .Where(l => l.RecommendationId == recommendationId)
                    .OrderByDescending(l => l.GeneratedAt)
                    .ToListAsync();
                return Ok(logs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving logs for recommendation {RecommendationId}", recommendationId);
                return StatusCode(500, new { message = "Error retrieving recommendation logs", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<RecommendationLog>> CreateRecommendationLog([FromBody] RecommendationLog log)
        {
            try
            {
                _context.RecommendationLogs.Add(log);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetRecommendationLog), new { id = log.Id }, log);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating recommendation log");
                return StatusCode(500, new { message = "Error creating recommendation log", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteRecommendationLog(Guid id)
        {
            try
            {
                var log = await _context.RecommendationLogs.FindAsync(id);
                if (log == null)
                    return NotFound(new { message = "Recommendation log not found" });

                _context.RecommendationLogs.Remove(log);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting recommendation log {LogId}", id);
                return StatusCode(500, new { message = "Error deleting recommendation log", error = ex.Message });
            }
        }
    }
}
