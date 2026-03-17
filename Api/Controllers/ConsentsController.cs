using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConsentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ConsentsController> _logger;

        public ConsentsController(AppDbContext context, ILogger<ConsentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Consent>>> GetConsents()
        {
            try
            {
                var consents = await _context.Consents.Include(c => c.User).ToListAsync();
                return Ok(consents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving consents");
                return StatusCode(500, new { message = "Error retrieving consents", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Consent>> GetConsent(Guid id)
        {
            try
            {
                var consent = await _context.Consents.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == id);
                if (consent == null)
                    return NotFound(new { message = "Consent not found" });
                return Ok(consent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving consent {ConsentId}", id);
                return StatusCode(500, new { message = "Error retrieving consent", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Consent>>> GetConsentsByUserId(Guid userId)
        {
            try
            {
                var consents = await _context.Consents
                    .Where(c => c.UserId == userId)
                    .ToListAsync();
                return Ok(consents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving consents for user {UserId}", userId);
                return StatusCode(500, new { message = "Error retrieving consents", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Consent>> CreateConsent([FromBody] Consent consent)
        {
            try
            {
                _context.Consents.Add(consent);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetConsent), new { id = consent.Id }, consent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating consent");
                return StatusCode(500, new { message = "Error creating consent", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Consent>> UpdateConsent(Guid id, [FromBody] Consent consent)
        {
            try
            {
                var existingConsent = await _context.Consents.FindAsync(id);
                if (existingConsent == null)
                    return NotFound(new { message = "Consent not found" });

                existingConsent.ConsentType = consent.ConsentType;
                existingConsent.ConsentGiven = consent.ConsentGiven;
                existingConsent.GivenAt = consent.GivenAt;

                _context.Consents.Update(existingConsent);
                await _context.SaveChangesAsync();
                return Ok(existingConsent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating consent {ConsentId}", id);
                return StatusCode(500, new { message = "Error updating consent", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteConsent(Guid id)
        {
            try
            {
                var consent = await _context.Consents.FindAsync(id);
                if (consent == null)
                    return NotFound(new { message = "Consent not found" });

                _context.Consents.Remove(consent);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting consent {ConsentId}", id);
                return StatusCode(500, new { message = "Error deleting consent", error = ex.Message });
            }
        }
    }
}
