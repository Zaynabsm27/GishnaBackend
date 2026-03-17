using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;
        private readonly ILogger<TransactionsController> _logger;

        public TransactionsController(
            ITransactionService transactionService,
            ILogger<TransactionsController> logger)
        {
            _transactionService = transactionService;
            _logger = logger;
        }

        // ================= GET ALL =================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactions()
        {
            try
            {
                var transactions = await _transactionService.GetAllTransactionsAsync();
                return Ok(transactions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transactions");
                return StatusCode(500, new { message = "Error retrieving transactions" });
            }
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public async Task<ActionResult<Transaction>> GetTransaction(Guid id)
        {
            try
            {
                var transaction = await _transactionService.GetTransactionByIdAsync(id);

                if (transaction == null)
                    return NotFound(new { message = "Transaction not found" });

                return Ok(transaction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transaction {TransactionId}", id);
                return StatusCode(500, new { message = "Error retrieving transaction" });
            }
        }

        // ================= GET BY WALLET =================
        [HttpGet("wallet/{walletId}")]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactionsByWalletId(Guid walletId)
        {
            try
            {
                var transactions = await _transactionService.GetTransactionsByWalletIdAsync(walletId);
                return Ok(transactions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transactions for wallet {WalletId}", walletId);
                return StatusCode(500, new { message = "Error retrieving transactions" });
            }
        }

        // ================= CREATE =================
        [HttpPost]
        public async Task<ActionResult<Transaction>> CreateTransaction([FromBody] Transaction transaction)
        {
            try
            {
                var createdTransaction = await _transactionService.CreateTransactionAsync(transaction);

                return CreatedAtAction(
                    nameof(GetTransaction),
                    new { id = createdTransaction.Id },
                    createdTransaction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating transaction");
                return StatusCode(500, new { message = "Error creating transaction" });
            }
        }

        // ================= UPDATE =================
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateTransaction(Guid id, [FromBody] Transaction transaction)
        {
            try
            {
                var success = await _transactionService.UpdateTransactionAsync(id, transaction);

                if (!success)
                    return NotFound(new { message = "Transaction not found" });

                return Ok(new { message = "Transaction updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating transaction {TransactionId}", id);
                return StatusCode(500, new { message = "Error updating transaction" });
            }
        }

        // ================= DELETE =================
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTransaction(Guid id)
        {
            try
            {
                var success = await _transactionService.DeleteTransactionAsync(id);

                if (!success)
                    return NotFound(new { message = "Transaction not found" });

                return Ok(new { message = "Transaction deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting transaction {TransactionId}", id);
                return StatusCode(500, new { message = "Error deleting transaction" });
            }
        }
    }
}