using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoanStatusHistoryController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LoanStatusHistoryController> _logger;

        public LoanStatusHistoryController(AppDbContext context, ILogger<LoanStatusHistoryController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoanStatusHistory>>> GetLoanStatusHistories()
        {
            try
            {
                var histories = await _context.LoanStatusHistories.Include(h => h.Loan).ToListAsync();
                return Ok(histories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loan status histories");
                return StatusCode(500, new { message = "Error retrieving loan status histories", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LoanStatusHistory>> GetLoanStatusHistory(Guid id)
        {
            try
            {
                var history = await _context.LoanStatusHistories.Include(h => h.Loan).FirstOrDefaultAsync(h => h.Id == id);
                if (history == null)
                    return NotFound(new { message = "Loan status history not found" });
                return Ok(history);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loan status history {HistoryId}", id);
                return StatusCode(500, new { message = "Error retrieving loan status history", error = ex.Message });
            }
        }

        [HttpGet("loan/{loanId}")]
        public async Task<ActionResult<IEnumerable<LoanStatusHistory>>> GetLoanStatusHistoriesByLoanId(Guid loanId)
        {
            try
            {
                var histories = await _context.LoanStatusHistories
                    .Where(h => h.LoanId == loanId)
                    .OrderByDescending(h => h.ChangedAt)
                    .ToListAsync();
                return Ok(histories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loan status histories for loan {LoanId}", loanId);
                return StatusCode(500, new { message = "Error retrieving loan status histories", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<LoanStatusHistory>> CreateLoanStatusHistory([FromBody] LoanStatusHistory history)
        {
            try
            {
                _context.LoanStatusHistories.Add(history);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetLoanStatusHistory), new { id = history.Id }, history);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating loan status history");
                return StatusCode(500, new { message = "Error creating loan status history", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteLoanStatusHistory(Guid id)
        {
            try
            {
                var history = await _context.LoanStatusHistories.FindAsync(id);
                if (history == null)
                    return NotFound(new { message = "Loan status history not found" });

                _context.LoanStatusHistories.Remove(history);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting loan status history {HistoryId}", id);
                return StatusCode(500, new { message = "Error deleting loan status history", error = ex.Message });
            }
        }
    }
}
