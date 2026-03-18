using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecommendationsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RecommendationsController> _logger;

        public RecommendationsController(AppDbContext context, ILogger<RecommendationsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Recommendation>>> GetRecommendations()
        {
            try
            {
                var recommendations = await _context.Recommendations.Include(r => r.User).Include(r => r.RecommendationLogs).ToListAsync();
                return Ok(recommendations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recommendations");
                return StatusCode(500, new { message = "Error retrieving recommendations", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Recommendation>> GetRecommendation(Guid id)
        {
            try
            {
                var recommendation = await _context.Recommendations.Include(r => r.User).Include(r => r.RecommendationLogs).FirstOrDefaultAsync(r => r.Id == id);
                if (recommendation == null)
                    return NotFound(new { message = "Recommendation not found" });
                return Ok(recommendation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recommendation {RecommendationId}", id);
                return StatusCode(500, new { message = "Error retrieving recommendation", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Recommendation>>> GetRecommendationsByUserId(Guid userId)
        {
            try
            {
                var recommendations = await _context.Recommendations
                    .Where(r => r.UserId == userId)
                    .Include(r => r.RecommendationLogs)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToListAsync();
                return Ok(recommendations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recommendations for user {UserId}", userId);
                return StatusCode(500, new { message = "Error retrieving recommendations", error = ex.Message });
            }
        }

        [HttpGet("wallet/{walletId}")]
        public async Task<ActionResult<IEnumerable<RecommendationInsight>>> GetRecommendationsByWallet(Guid walletId)
        {
            try
            {
                var wallet = await _context.Wallets.AsNoTracking().FirstOrDefaultAsync(w => w.Id == walletId);
                if (wallet == null)
                    return NotFound(new { message = "Wallet not found" });

                var transactions = await _context.Transactions
                    .AsNoTracking()
                    .Where(t => t.WalletId == walletId)
                    .OrderByDescending(t => t.CreatedAt)
                    .Take(50)
                    .ToListAsync();

                var totalIncome = transactions.Where(t => t.Type == "income").Sum(t => t.Amount);
                var totalExpenses = transactions.Where(t => t.Type == "expense").Sum(t => t.Amount);

                var insights = new List<RecommendationInsight>();

                if (!transactions.Any())
                {
                    insights.Add(new RecommendationInsight
                    {
                        Title = "Start tracking transactions",
                        Description = "Add a few income and expense entries to unlock more personalized recommendations."
                    });
                }
                else
                {
                    if (wallet.MonthlyBudget > 0 && totalExpenses > wallet.MonthlyBudget)
                    {
                        insights.Add(new RecommendationInsight
                        {
                            Title = "Budget exceeded",
                            Description = $"Your recorded expenses are above the current budget of {wallet.MonthlyBudget:N2}."
                        });
                    }

                    if (totalIncome > 0 && totalExpenses > totalIncome)
                    {
                        insights.Add(new RecommendationInsight
                        {
                            Title = "Spending is higher than income",
                            Description = "Recent expenses are higher than income. Consider reducing non-essential spending."
                        });
                    }

                    if (totalIncome > totalExpenses)
                    {
                        insights.Add(new RecommendationInsight
                        {
                            Title = "Healthy cash flow",
                            Description = "Your recent income is covering your expenses. Keep building on that trend."
                        });
                    }
                }

                if (!insights.Any())
                {
                    insights.Add(new RecommendationInsight
                    {
                        Title = "Financial activity looks stable",
                        Description = "No urgent recommendation was detected from your recent transaction history."
                    });
                }

                return Ok(insights);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving wallet recommendations for wallet {WalletId}", walletId);
                return StatusCode(500, new { message = "Error retrieving recommendations", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Recommendation>> CreateRecommendation([FromBody] Recommendation recommendation)
        {
            try
            {
                _context.Recommendations.Add(recommendation);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetRecommendation), new { id = recommendation.Id }, recommendation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating recommendation");
                return StatusCode(500, new { message = "Error creating recommendation", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Recommendation>> UpdateRecommendation(Guid id, [FromBody] Recommendation recommendation)
        {
            try
            {
                var existingRecommendation = await _context.Recommendations.FindAsync(id);
                if (existingRecommendation == null)
                    return NotFound(new { message = "Recommendation not found" });

                existingRecommendation.Title = recommendation.Title;
                existingRecommendation.Description = recommendation.Description;
                existingRecommendation.RecommendationType = recommendation.RecommendationType;

                _context.Recommendations.Update(existingRecommendation);
                await _context.SaveChangesAsync();
                return Ok(existingRecommendation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating recommendation {RecommendationId}", id);
                return StatusCode(500, new { message = "Error updating recommendation", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteRecommendation(Guid id)
        {
            try
            {
                var recommendation = await _context.Recommendations.FindAsync(id);
                if (recommendation == null)
                    return NotFound(new { message = "Recommendation not found" });

                _context.Recommendations.Remove(recommendation);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting recommendation {RecommendationId}", id);
                return StatusCode(500, new { message = "Error deleting recommendation", error = ex.Message });
            }
        }
    }

    public class RecommendationInsight
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
