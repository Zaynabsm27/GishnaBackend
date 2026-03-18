using System.Text.Json.Serialization;
using InclusiveFinanceApp.Api.Services;
using InclusiveFinanceApp.Common.Models;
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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransactionResponse>>> GetTransactions()
        {
            try
            {
                var transactions = await _transactionService.GetAllTransactionsAsync();
                return Ok(transactions
                    .OrderByDescending(t => t.CreatedAt)
                    .Select(MapTransaction));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transactions");
                return StatusCode(500, new { message = "Error retrieving transactions" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TransactionResponse>> GetTransaction(Guid id)
        {
            try
            {
                var transaction = await _transactionService.GetTransactionByIdAsync(id);

                if (transaction == null)
                    return NotFound(new { message = "Transaction not found" });

                return Ok(MapTransaction(transaction));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transaction {TransactionId}", id);
                return StatusCode(500, new { message = "Error retrieving transaction" });
            }
        }

        [HttpGet("wallet/{walletId}")]
        public async Task<ActionResult<IEnumerable<TransactionResponse>>> GetTransactionsByWalletId(Guid walletId)
        {
            try
            {
                var transactions = await _transactionService.GetTransactionsByWalletIdAsync(walletId);
                return Ok(transactions.Select(MapTransaction));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transactions for wallet {WalletId}", walletId);
                return StatusCode(500, new { message = "Error retrieving transactions" });
            }
        }

        [HttpPost]
        public async Task<ActionResult<TransactionResponse>> CreateTransaction([FromBody] CreateTransactionRequest request)
        {
            try
            {
                var transaction = new Transaction
                {
                    WalletId = request.WalletId,
                    CategoryId = request.CategoryId,
                    Type = request.Type,
                    Amount = request.Amount,
                    Description = request.Description,
                    Status = string.IsNullOrWhiteSpace(request.Status) ? "completed" : request.Status,
                    TransactionDate = request.TransactionDate ?? request.CreatedAt ?? DateTime.UtcNow,
                    CreatedAt = request.CreatedAt ?? DateTime.UtcNow
                };

                var createdTransaction = await _transactionService.CreateTransactionAsync(transaction);
                var hydratedTransaction = await _transactionService.GetTransactionByIdAsync(createdTransaction.Id) ?? createdTransaction;

                return CreatedAtAction(
                    nameof(GetTransaction),
                    new { id = createdTransaction.Id },
                    MapTransaction(hydratedTransaction));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating transaction");
                return StatusCode(500, new { message = "Error creating transaction" });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateTransaction(Guid id, [FromBody] UpdateTransactionRequest request)
        {
            try
            {
                var success = await _transactionService.UpdateTransactionAsync(id, new Transaction
                {
                    Type = request.Type,
                    Amount = request.Amount,
                    Description = request.Description,
                    CategoryId = request.CategoryId,
                    Status = string.IsNullOrWhiteSpace(request.Status) ? "completed" : request.Status,
                    TransactionDate = request.TransactionDate ?? DateTime.UtcNow
                });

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

        private static TransactionResponse MapTransaction(Transaction transaction) => new()
        {
            Id = transaction.Id,
            WalletId = transaction.WalletId,
            CategoryId = transaction.CategoryId,
            CategoryName = transaction.Category?.Name ?? "General",
            Type = transaction.Type,
            Amount = transaction.Amount,
            Description = transaction.Description,
            Status = transaction.Status,
            TransactionDate = transaction.TransactionDate,
            CreatedAt = transaction.CreatedAt
        };
    }

    public class CreateTransactionRequest
    {
        [JsonPropertyName("walletId")]
        public Guid WalletId { get; set; }

        [JsonPropertyName("categoryId")]
        public Guid? CategoryId { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; } = "expense";

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("transactionDate")]
        public DateTime? TransactionDate { get; set; }

        [JsonPropertyName("createdAt")]
        public DateTime? CreatedAt { get; set; }
    }

    public class UpdateTransactionRequest
    {
        public Guid? CategoryId { get; set; }
        public string Type { get; set; } = "expense";
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public DateTime? TransactionDate { get; set; }
    }

    public class TransactionResponse
    {
        public Guid Id { get; set; }
        public Guid WalletId { get; set; }
        public Guid? CategoryId { get; set; }
        public string CategoryName { get; set; } = "General";
        public string Type { get; set; } = "expense";
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; } = "completed";
        public DateTime TransactionDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
