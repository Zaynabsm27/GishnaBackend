using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecommendationsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RecommendationsController> _logger;

        public RecommendationsController(AppDbContext context, ILogger<RecommendationsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Recommendation>>> GetRecommendations()
        {
            try
            {
                var recommendations = await _context.Recommendations.Include(r => r.User).Include(r => r.RecommendationLogs).ToListAsync();
                return Ok(recommendations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recommendations");
                return StatusCode(500, new { message = "Error retrieving recommendations", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Recommendation>> GetRecommendation(Guid id)
        {
            try
            {
                var recommendation = await _context.Recommendations.Include(r => r.User).Include(r => r.RecommendationLogs).FirstOrDefaultAsync(r => r.Id == id);
                if (recommendation == null)
                    return NotFound(new { message = "Recommendation not found" });
                return Ok(recommendation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recommendation {RecommendationId}", id);
                return StatusCode(500, new { message = "Error retrieving recommendation", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Recommendation>>> GetRecommendationsByUserId(Guid userId)
        {
            try
            {
                var recommendations = await _context.Recommendations
                    .Where(r => r.UserId == userId)
                    .Include(r => r.RecommendationLogs)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToListAsync();
                return Ok(recommendations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recommendations for user {UserId}", userId);
                return StatusCode(500, new { message = "Error retrieving recommendations", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Recommendation>> CreateRecommendation([FromBody] Recommendation recommendation)
        {
            try
            {
                _context.Recommendations.Add(recommendation);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetRecommendation), new { id = recommendation.Id }, recommendation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating recommendation");
                return StatusCode(500, new { message = "Error creating recommendation", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Recommendation>> UpdateRecommendation(Guid id, [FromBody] Recommendation recommendation)
        {
            try
            {
                var existingRecommendation = await _context.Recommendations.FindAsync(id);
                if (existingRecommendation == null)
                    return NotFound(new { message = "Recommendation not found" });

                existingRecommendation.Title = recommendation.Title;
                existingRecommendation.Description = recommendation.Description;
                existingRecommendation.RecommendationType = recommendation.RecommendationType;

                _context.Recommendations.Update(existingRecommendation);
                await _context.SaveChangesAsync();
                return Ok(existingRecommendation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating recommendation {RecommendationId}", id);
                return StatusCode(500, new { message = "Error updating recommendation", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteRecommendation(Guid id)
        {
            try
            {
                var recommendation = await _context.Recommendations.FindAsync(id);
                if (recommendation == null)
                    return NotFound(new { message = "Recommendation not found" });

                _context.Recommendations.Remove(recommendation);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting recommendation {RecommendationId}", id);
                return StatusCode(500, new { message = "Error deleting recommendation", error = ex.Message });
            }
        }
    }
}
