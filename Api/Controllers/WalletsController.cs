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
        public async Task<ActionResult<IEnumerable<Wallet>>> GetWallets()
        {
            try
            {
                var wallets = await _context.Wallets
                    .Include(w => w.User)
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
        public async Task<ActionResult<Wallet>> GetWallet(Guid id)
        {
            try
            {
                var wallet = await _context.Wallets
                    .Include(w => w.User)
                    .FirstOrDefaultAsync(w => w.Id == id);

                if (wallet == null)
                    return NotFound(new { message = "Wallet not found" });

                return Ok(wallet);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving wallet {WalletId}", id);
                return StatusCode(500, new { message = "Error retrieving wallet", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Wallet>>> GetWalletsByUserId(Guid userId)
        {
            try
            {
                var wallets = await _context.Wallets
                    .Where(w => w.UserId == userId)
                    .ToListAsync();

                return Ok(wallets);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving wallets for user {UserId}", userId);
                return StatusCode(500, new { message = "Error retrieving wallets", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Wallet>> CreateWallet([FromBody] Wallet wallet)
        {
            try
            {
                wallet.CreatedAt = DateTime.UtcNow;   

                _context.Wallets.Add(wallet);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetWallet), new { id = wallet.Id }, wallet);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating wallet");
                return StatusCode(500, new { message = "Error creating wallet", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Wallet>> UpdateWallet(Guid id, [FromBody] Wallet wallet)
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

                return Ok(existingWallet);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating wallet {WalletId}", id);
                return StatusCode(500, new { message = "Error updating wallet", error = ex.Message });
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
    }
}