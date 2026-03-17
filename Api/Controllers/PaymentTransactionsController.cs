using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentTransactionsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<PaymentTransactionsController> _logger;

        public PaymentTransactionsController(AppDbContext context, ILogger<PaymentTransactionsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentTransaction>>> GetPaymentTransactions()
        {
            try
            {
                var transactions = await _context.PaymentTransactions.Include(t => t.User).ToListAsync();
                return Ok(transactions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment transactions");
                return StatusCode(500, new { message = "Error retrieving payment transactions", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentTransaction>> GetPaymentTransaction(Guid id)
        {
            try
            {
                var transaction = await _context.PaymentTransactions.Include(t => t.User).FirstOrDefaultAsync(t => t.Id == id);
                if (transaction == null)
                    return NotFound(new { message = "Payment transaction not found" });
                return Ok(transaction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment transaction {TransactionId}", id);
                return StatusCode(500, new { message = "Error retrieving payment transaction", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<PaymentTransaction>>> GetPaymentTransactionsByUserId(Guid userId)
        {
            try
            {
                var transactions = await _context.PaymentTransactions
                    .Where(t => t.UserId == userId)
                    .OrderByDescending(t => t.CreatedAt)
                    .ToListAsync();
                return Ok(transactions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment transactions for user {UserId}", userId);
                return StatusCode(500, new { message = "Error retrieving payment transactions", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<PaymentTransaction>> CreatePaymentTransaction([FromBody] PaymentTransaction transaction)
        {
            try
            {
                _context.PaymentTransactions.Add(transaction);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetPaymentTransaction), new { id = transaction.Id }, transaction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment transaction");
                return StatusCode(500, new { message = "Error creating payment transaction", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PaymentTransaction>> UpdatePaymentTransaction(Guid id, [FromBody] PaymentTransaction transaction)
        {
            try
            {
                var existingTransaction = await _context.PaymentTransactions.FindAsync(id);
                if (existingTransaction == null)
                    return NotFound(new { message = "Payment transaction not found" });

                existingTransaction.Amount = transaction.Amount;
                existingTransaction.TransactionType = transaction.TransactionType;
                existingTransaction.Status = transaction.Status;

                _context.PaymentTransactions.Update(existingTransaction);
                await _context.SaveChangesAsync();
                return Ok(existingTransaction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating payment transaction {TransactionId}", id);
                return StatusCode(500, new { message = "Error updating payment transaction", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePaymentTransaction(Guid id)
        {
            try
            {
                var transaction = await _context.PaymentTransactions.FindAsync(id);
                if (transaction == null)
                    return NotFound(new { message = "Payment transaction not found" });

                _context.PaymentTransactions.Remove(transaction);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting payment transaction {TransactionId}", id);
                return StatusCode(500, new { message = "Error deleting payment transaction", error = ex.Message });
            }
        }
    }
}
