using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LoansController> _logger;

        public LoansController(AppDbContext context, ILogger<LoansController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Loan>>> GetLoans()
        {
            try
            {
                var loans = await _context.Loans.Include(l => l.User).Include(l => l.LoanDocuments).Include(l => l.StatusHistory).ToListAsync();
                return Ok(loans);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loans");
                return StatusCode(500, new { message = "Error retrieving loans", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Loan>> GetLoan(Guid id)
        {
            try
            {
                var loan = await _context.Loans.Include(l => l.User).Include(l => l.LoanDocuments).Include(l => l.StatusHistory).FirstOrDefaultAsync(l => l.Id == id);
                if (loan == null)
                    return NotFound(new { message = "Loan not found" });
                return Ok(loan);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loan {LoanId}", id);
                return StatusCode(500, new { message = "Error retrieving loan", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Loan>>> GetLoansByUserId(Guid userId)
        {
            try
            {
                var loans = await _context.Loans
                    .Where(l => l.UserId == userId)
                    .Include(l => l.LoanDocuments)
                    .Include(l => l.StatusHistory)
                    .ToListAsync();
                return Ok(loans);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loans for user {UserId}", userId);
                return StatusCode(500, new { message = "Error retrieving loans", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Loan>> CreateLoan([FromBody] Loan loan)
        {
            try
            {
                _context.Loans.Add(loan);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetLoan), new { id = loan.Id }, loan);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating loan");
                return StatusCode(500, new { message = "Error creating loan", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Loan>> UpdateLoan(Guid id, [FromBody] Loan loan)
        {
            try
            {
                var existingLoan = await _context.Loans.FindAsync(id);
                if (existingLoan == null)
                    return NotFound(new { message = "Loan not found" });

                existingLoan.Amount = loan.Amount;
                existingLoan.InterestRate = loan.InterestRate;
                existingLoan.Status = loan.Status;
                existingLoan.UpdatedAt = DateTime.UtcNow;

                _context.Loans.Update(existingLoan);
                await _context.SaveChangesAsync();
                return Ok(existingLoan);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating loan {LoanId}", id);
                return StatusCode(500, new { message = "Error updating loan", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteLoan(Guid id)
        {
            try
            {
                var loan = await _context.Loans.FindAsync(id);
                if (loan == null)
                    return NotFound(new { message = "Loan not found" });

                _context.Loans.Remove(loan);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting loan {LoanId}", id);
                return StatusCode(500, new { message = "Error deleting loan", error = ex.Message });
            }
        }
    }
}
