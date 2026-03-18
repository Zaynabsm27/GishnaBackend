using InclusiveFinanceApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FinancialProfilesController : ControllerBase
    {
        private readonly ISupabaseService _supabaseService;
        private readonly ILogger<FinancialProfilesController> _logger;

        public FinancialProfilesController(
            ISupabaseService supabaseService,
            ILogger<FinancialProfilesController> logger)
        {
            _supabaseService = supabaseService;
            _logger = logger;
        }

        private Guid GetUserId()
        {
            var userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                User.FindFirstValue(JwtRegisteredClaimNames.Sub) ??
                User.FindFirstValue("sub");

            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedAccessException("User id claim is missing.");

            return Guid.Parse(userId);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            try
            {
                var userId = GetUserId();
                var profile = await _supabaseService.GetFinancialProfileByUserIdAsync(userId);
                if (profile == null)
                    return NotFound(new { message = "Financial profile not found" });

                return Ok(profile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving financial profile");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(Guid userId)
        {
            try
            {
                var profile = await _supabaseService.GetFinancialProfileByUserIdAsync(userId);
                if (profile == null)
                    return NotFound(new { message = "Financial profile not found" });

                return Ok(profile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving financial profile for user {UserId}", userId);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] FinancialProfileRequest request)
        {
            try
            {
                request.UserId = GetUserId();

                var existing = await _supabaseService.GetFinancialProfileByUserIdAsync(request.UserId);
                if (existing != null)
                    return BadRequest(new { message = "Financial profile already exists" });

                if (request.MonthlyIncome < 0 || request.MonthlyExpenses < 0)
                    return BadRequest(new { message = "Income and expenses cannot be negative" });

                if (request.Dependents < 0)
                    return BadRequest(new { message = "Dependents cannot be negative" });

                var profile = await _supabaseService.CreateFinancialProfileAsync(request);
                return CreatedAtAction(nameof(GetMyProfile), profile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating financial profile");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] FinancialProfileRequest request)
        {
            try
            {
                var userId = GetUserId();
                var existing = await _supabaseService.GetFinancialProfileByUserIdAsync(userId);
                if (existing == null)
                    return NotFound(new { message = "Financial profile not found" });

                if (request.MonthlyIncome < 0 || request.MonthlyExpenses < 0)
                    return BadRequest(new { message = "Income and expenses cannot be negative" });

                if (request.Dependents < 0)
                    return BadRequest(new { message = "Dependents cannot be negative" });

                request.UserId = userId;
                var updated = await _supabaseService.UpdateFinancialProfileAsync(userId, request);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating financial profile");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPut("user/{userId}")]
        public async Task<IActionResult> UpdateByUserId(Guid userId, [FromBody] FinancialProfileRequest request)
        {
            try
            {
                request.UserId = userId;

                var existing = await _supabaseService.GetFinancialProfileByUserIdAsync(userId);
                if (existing == null)
                    return NotFound(new { message = "Financial profile not found" });

                var updated = await _supabaseService.UpdateFinancialProfileAsync(userId, request);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating financial profile for user {UserId}", userId);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Delete()
        {
            try
            {
                var userId = GetUserId();
                await _supabaseService.DeleteFinancialProfileAsync(userId);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting financial profile");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }
    }
}
