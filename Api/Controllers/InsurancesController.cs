using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InsurancesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<InsurancesController> _logger;

        public InsurancesController(AppDbContext context, ILogger<InsurancesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/insurances
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Insurance>>> GetInsurances()
        {
            try
            {
                var insurances = await _context.Insurances
                    .AsNoTracking()
                    .ToListAsync();
                return Ok(insurances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all insurances");
                return StatusCode(500, new { message = "Error retrieving insurances", error = ex.Message });
            }
        }

        // GET: api/insurances/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Insurance>> GetInsurance(Guid id)
        {
            try
            {
                var insurance = await _context.Insurances
                    .AsNoTracking()
                    .FirstOrDefaultAsync(i => i.Id == id);

                if (insurance == null)
                    return NotFound(new { message = "Insurance not found" });

                return Ok(insurance);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurance {InsuranceId}", id);
                return StatusCode(500, new { message = "Error retrieving insurance", error = ex.Message });
            }
        }

        // GET: api/insurances/user/{userId}
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Insurance>>> GetInsurancesByUserId(Guid userId)
        {
            try
            {
                var insurances = await _context.Insurances
                    .Where(i => i.UserId == userId)
                    .AsNoTracking()
                    .ToListAsync();

                return Ok(insurances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurances for user {UserId}", userId);
                return StatusCode(500, new { message = "Error retrieving insurances", error = ex.Message });
            }
        }

        // POST: api/insurances
        [HttpPost]
        public async Task<ActionResult<Insurance>> CreateInsurance([FromBody] Insurance insurance)
        {
            try
            {
                insurance.Id = Guid.NewGuid();
                insurance.CreatedAt = DateTime.UtcNow;

                _context.Insurances.Add(insurance);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetInsurance), new { id = insurance.Id }, insurance);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating insurance");
                return StatusCode(500, new { message = "Error creating insurance", error = ex.Message });
            }
        }

        // PUT: api/insurances/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<Insurance>> UpdateInsurance(Guid id, [FromBody] Insurance insurance)
        {
            try
            {
                var existingInsurance = await _context.Insurances.FindAsync(id);
                if (existingInsurance == null)
                    return NotFound(new { message = "Insurance not found" });

                // Update all relevant fields
                existingInsurance.PolicyNumber = insurance.PolicyNumber;
                existingInsurance.Premium = insurance.Premium;
                existingInsurance.Coverage = insurance.Coverage;
                existingInsurance.Type = insurance.Type;
                existingInsurance.Provider = insurance.Provider;
                existingInsurance.Beneficiaries = insurance.Beneficiaries;
                existingInsurance.StartDate = insurance.StartDate;
                existingInsurance.EndDate = insurance.EndDate;

                await _context.SaveChangesAsync();
                return Ok(existingInsurance);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating insurance {InsuranceId}", id);
                return StatusCode(500, new { message = "Error updating insurance", error = ex.Message });
            }
        }

        // DELETE: api/insurances/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteInsurance(Guid id)
        {
            try
            {
                var insurance = await _context.Insurances.FindAsync(id);
                if (insurance == null)
                    return NotFound(new { message = "Insurance not found" });

                _context.Insurances.Remove(insurance);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting insurance {InsuranceId}", id);
                return StatusCode(500, new { message = "Error deleting insurance", error = ex.Message });
            }
        }
    }
}