using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChartsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ChartsController> _logger;

        public ChartsController(AppDbContext context, ILogger<ChartsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("monthly-income-expenses/{walletId}")]
        public async Task<IActionResult> GetMonthlyIncomeExpenses(Guid walletId)
        {
            try
            {
                var startDate = DateTime.UtcNow.AddMonths(-5);

                var transactions = await _context.Transactions
                    .AsNoTracking()
                    .Where(t => t.WalletId == walletId && t.TransactionDate >= startDate)
                    .ToListAsync();

                var months = Enumerable.Range(0, 6)
                    .Select(offset => new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(-5 + offset))
                    .ToList();

                var labels = months.Select(m => m.ToString("MMM yyyy")).ToList();
                var incomeData = new List<decimal>();
                var expenseData = new List<decimal>();

                foreach (var month in months)
                {
                    var monthTransactions = transactions.Where(t =>
                        t.TransactionDate.Year == month.Year &&
                        t.TransactionDate.Month == month.Month);

                    incomeData.Add(monthTransactions.Where(t => t.Type == "income").Sum(t => t.Amount));
                    expenseData.Add(monthTransactions.Where(t => t.Type == "expense").Sum(t => t.Amount));
                }

                return Ok(new
                {
                    data = new
                    {
                        labels,
                        datasets = new object[]
                        {
                            new
                            {
                                label = "Income",
                                data = incomeData,
                                backgroundColor = "#34d399"
                            },
                            new
                            {
                                label = "Expenses",
                                data = expenseData,
                                backgroundColor = "#f87171"
                            }
                        }
                    },
                    options = new
                    {
                        responsive = true,
                        maintainAspectRatio = false
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating monthly income expenses chart for wallet {WalletId}", walletId);
                return StatusCode(500, new { message = "Error generating chart data" });
            }
        }
    }
}
