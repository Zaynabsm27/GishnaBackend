using System.Text.Json.Serialization;
using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalletsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<WalletsController> _logger;

        public WalletsController(AppDbContext context, ILogger<WalletsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WalletResponse>>> GetWallets()
        {
            try
            {
                var wallets = await _context.Wallets
                    .AsNoTracking()
                    .OrderBy(w => w.CreatedAt)
                    .Select(w => MapWallet(w))
                    .ToListAsync();

                return Ok(wallets);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving wallets");
                return StatusCode(500, new { message = "Error retrieving wallets", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WalletResponse>> GetWallet(Guid id)
        {
            try
            {
                var wallet = await _context.Wallets
                    .AsNoTracking()
                    .FirstOrDefaultAsync(w => w.Id == id);

                if (wallet == null)
                    return NotFound(new { message = "Wallet not found" });

                return Ok(MapWallet(wallet));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving wallet {WalletId}", id);
                return StatusCode(500, new { message = "Error retrieving wallet", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<WalletResponse>> GetWalletByUserId(Guid userId)
        {
            try
            {
                var wallet = await _context.Wallets
                    .AsNoTracking()
                    .Where(w => w.UserId == userId)
                    .OrderBy(w => w.CreatedAt)
                    .FirstOrDefaultAsync();

                if (wallet == null)
                    return NotFound(new { message = "Wallet not found for user" });

                return Ok(MapWallet(wallet));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving wallet for user {UserId}", userId);
                return StatusCode(500, new { message = "Error retrieving wallet", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<WalletResponse>> CreateWallet([FromBody] Wallet wallet)
        {
            try
            {
                wallet.CreatedAt = DateTime.UtcNow;

                _context.Wallets.Add(wallet);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetWallet), new { id = wallet.Id }, MapWallet(wallet));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating wallet");
                return StatusCode(500, new { message = "Error creating wallet", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<WalletResponse>> UpdateWallet(Guid id, [FromBody] Wallet wallet)
        {
            try
            {
                var existingWallet = await _context.Wallets.FindAsync(id);

                if (existingWallet == null)
                    return NotFound(new { message = "Wallet not found" });

                existingWallet.Balance = wallet.Balance;
                existingWallet.Currency = wallet.Currency;
                existingWallet.MonthlyBudget = wallet.MonthlyBudget;

                await _context.SaveChangesAsync();

                return Ok(MapWallet(existingWallet));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating wallet {WalletId}", id);
                return StatusCode(500, new { message = "Error updating wallet", error = ex.Message });
            }
        }

        [HttpPut("{id}/budget")]
        public async Task<ActionResult<WalletResponse>> UpdateWalletBudget(Guid id, [FromBody] UpdateWalletBudgetRequest request)
        {
            try
            {
                var existingWallet = await _context.Wallets.FindAsync(id);

                if (existingWallet == null)
                    return NotFound(new { message = "Wallet not found" });

                existingWallet.MonthlyBudget = request.MonthlyBudget;
                await _context.SaveChangesAsync();

                return Ok(MapWallet(existingWallet));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating wallet budget {WalletId}", id);
                return StatusCode(500, new { message = "Error updating wallet budget", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteWallet(Guid id)
        {
            try
            {
                var wallet = await _context.Wallets.FindAsync(id);

                if (wallet == null)
                    return NotFound(new { message = "Wallet not found" });

                _context.Wallets.Remove(wallet);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting wallet {WalletId}", id);
                return StatusCode(500, new { message = "Error deleting wallet", error = ex.Message });
            }
        }

        private static WalletResponse MapWallet(Wallet wallet) => new()
        {
            Id = wallet.Id,
            UserId = wallet.UserId,
            Balance = wallet.Balance,
            Currency = wallet.Currency,
            MonthlyBudget = wallet.MonthlyBudget,
            CreatedAt = wallet.CreatedAt
        };
    }

    public class UpdateWalletBudgetRequest
    {
        [JsonPropertyName("monthly_budget")]
        public decimal MonthlyBudget { get; set; }
    }

    public class WalletResponse
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public decimal Balance { get; set; }
        public string Currency { get; set; } = "MUR";
        public decimal MonthlyBudget { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
