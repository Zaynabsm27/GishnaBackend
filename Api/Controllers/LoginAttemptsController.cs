using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginAttemptsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LoginAttemptsController> _logger;

        public LoginAttemptsController(AppDbContext context, ILogger<LoginAttemptsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoginAttempt>>> GetLoginAttempts()
        {
            try
            {
                var attempts = await _context.LoginAttempts.Include(a => a.User).ToListAsync();
                return Ok(attempts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving login attempts");
                return StatusCode(500, new { message = "Error retrieving login attempts", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LoginAttempt>> GetLoginAttempt(Guid id)
        {
            try
            {
                var attempt = await _context.LoginAttempts.Include(a => a.User).FirstOrDefaultAsync(a => a.Id == id);
                if (attempt == null)
                    return NotFound(new { message = "Login attempt not found" });
                return Ok(attempt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving login attempt {AttemptId}", id);
                return StatusCode(500, new { message = "Error retrieving login attempt", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<LoginAttempt>>> GetLoginAttemptsByUserId(Guid userId)
        {
            try
            {
                var attempts = await _context.LoginAttempts
                    .Where(a => a.UserId == userId)
                    .OrderByDescending(a => a.AttemptedAt)
                    .ToListAsync();
                return Ok(attempts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving login attempts for user {UserId}", userId);
                return StatusCode(500, new { message = "Error retrieving login attempts", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<LoginAttempt>> CreateLoginAttempt([FromBody] LoginAttempt attempt)
        {
            try
            {
                _context.LoginAttempts.Add(attempt);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetLoginAttempt), new { id = attempt.Id }, attempt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating login attempt");
                return StatusCode(500, new { message = "Error creating login attempt", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteLoginAttempt(Guid id)
        {
            try
            {
                var attempt = await _context.LoginAttempts.FindAsync(id);
                if (attempt == null)
                    return NotFound(new { message = "Login attempt not found" });

                _context.LoginAttempts.Remove(attempt);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting login attempt {AttemptId}", id);
                return StatusCode(500, new { message = "Error deleting login attempt", error = ex.Message });
            }
        }
    }
}
