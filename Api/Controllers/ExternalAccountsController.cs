using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExternalAccountsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ExternalAccountsController> _logger;

        public ExternalAccountsController(AppDbContext context, ILogger<ExternalAccountsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExternalAccount>>> GetExternalAccounts()
        {
            try
            {
                var accounts = await _context.ExternalAccounts.Include(a => a.User).ToListAsync();
                return Ok(accounts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving external accounts");
                return StatusCode(500, new { message = "Error retrieving external accounts", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ExternalAccount>> GetExternalAccount(Guid id)
        {
            try
            {
                var account = await _context.ExternalAccounts.Include(a => a.User).FirstOrDefaultAsync(a => a.Id == id);
                if (account == null)
                    return NotFound(new { message = "External account not found" });
                return Ok(account);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving external account {AccountId}", id);
                return StatusCode(500, new { message = "Error retrieving external account", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<ExternalAccount>>> GetExternalAccountsByUserId(Guid userId)
        {
            try
            {
                var accounts = await _context.ExternalAccounts
                    .Where(a => a.UserId == userId)
                    .ToListAsync();
                return Ok(accounts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving external accounts for user {UserId}", userId);
                return StatusCode(500, new { message = "Error retrieving external accounts", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<ExternalAccount>> CreateExternalAccount([FromBody] ExternalAccount account)
        {
            try
            {
                _context.ExternalAccounts.Add(account);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetExternalAccount), new { id = account.Id }, account);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating external account");
                return StatusCode(500, new { message = "Error creating external account", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ExternalAccount>> UpdateExternalAccount(Guid id, [FromBody] ExternalAccount account)
        {
            try
            {
                var existingAccount = await _context.ExternalAccounts.FindAsync(id);
                if (existingAccount == null)
                    return NotFound(new { message = "External account not found" });

                existingAccount.BankName = account.BankName;
                existingAccount.AccountNumber = account.AccountNumber;
                existingAccount.AccountType = account.AccountType;

                _context.ExternalAccounts.Update(existingAccount);
                await _context.SaveChangesAsync();
                return Ok(existingAccount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating external account {AccountId}", id);
                return StatusCode(500, new { message = "Error updating external account", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteExternalAccount(Guid id)
        {
            try
            {
                var account = await _context.ExternalAccounts.FindAsync(id);
                if (account == null)
                    return NotFound(new { message = "External account not found" });

                _context.ExternalAccounts.Remove(account);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting external account {AccountId}", id);
                return StatusCode(500, new { message = "Error deleting external account", error = ex.Message });
            }
        }
    }
}
