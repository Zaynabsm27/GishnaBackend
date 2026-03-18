using Microsoft.AspNetCore.Mvc;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/insurance-claims")]
    public class InsuranceClaimsController : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateClaim([FromBody] InsuranceClaimRequest request)
        {
            return Ok(new
            {
                message = "Claim submitted successfully",
                insuranceId = request.InsuranceId,
                amount = request.Amount,
                description = request.Description,
                submittedAt = DateTime.UtcNow
            });
        }
    }

    public class InsuranceClaimRequest
    {
        public Guid InsuranceId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }
}
