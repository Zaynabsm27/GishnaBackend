using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InsurancePaymentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<InsurancePaymentsController> _logger;

        public InsurancePaymentsController(AppDbContext context, ILogger<InsurancePaymentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InsurancePayment>>> GetInsurancePayments()
        {
            try
            {
                var payments = await _context.InsurancePayments.Include(p => p.Insurance).ToListAsync();
                return Ok(payments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurance payments");
                return StatusCode(500, new { message = "Error retrieving insurance payments", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InsurancePayment>> GetInsurancePayment(Guid id)
        {
            try
            {
                var payment = await _context.InsurancePayments.Include(p => p.Insurance).FirstOrDefaultAsync(p => p.Id == id);
                if (payment == null)
                    return NotFound(new { message = "Insurance payment not found" });
                return Ok(payment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurance payment {PaymentId}", id);
                return StatusCode(500, new { message = "Error retrieving insurance payment", error = ex.Message });
            }
        }

        [HttpGet("insurance/{insuranceId}")]
        public async Task<ActionResult<IEnumerable<InsurancePayment>>> GetInsurancePaymentsByInsuranceId(Guid insuranceId)
        {
            try
            {
                var payments = await _context.InsurancePayments
                    .Where(p => p.InsuranceId == insuranceId)
                    .OrderByDescending(p => p.PaidAt)
                    .ToListAsync();
                return Ok(payments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurance payments for insurance {InsuranceId}", insuranceId);
                return StatusCode(500, new { message = "Error retrieving insurance payments", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<InsurancePayment>> CreateInsurancePayment([FromBody] InsurancePayment payment)
        {
            try
            {
                _context.InsurancePayments.Add(payment);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetInsurancePayment), new { id = payment.Id }, payment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating insurance payment");
                return StatusCode(500, new { message = "Error creating insurance payment", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<InsurancePayment>> UpdateInsurancePayment(Guid id, [FromBody] InsurancePayment payment)
        {
            try
            {
                var existingPayment = await _context.InsurancePayments.FindAsync(id);
                if (existingPayment == null)
                    return NotFound(new { message = "Insurance payment not found" });

                existingPayment.Amount = payment.Amount;
                existingPayment.PaidAt = payment.PaidAt;

                _context.InsurancePayments.Update(existingPayment);
                await _context.SaveChangesAsync();
                return Ok(existingPayment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating insurance payment {PaymentId}", id);
                return StatusCode(500, new { message = "Error updating insurance payment", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteInsurancePayment(Guid id)
        {
            try
            {
                var payment = await _context.InsurancePayments.FindAsync(id);
                if (payment == null)
                    return NotFound(new { message = "Insurance payment not found" });

                _context.InsurancePayments.Remove(payment);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting insurance payment {PaymentId}", id);
                return StatusCode(500, new { message = "Error deleting insurance payment", error = ex.Message });
            }
        }
    }
}
