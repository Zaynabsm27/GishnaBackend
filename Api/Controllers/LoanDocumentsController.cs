using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoanDocumentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LoanDocumentsController> _logger;

        public LoanDocumentsController(AppDbContext context, ILogger<LoanDocumentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoanDocument>>> GetLoanDocuments()
        {
            try
            {
                var documents = await _context.LoanDocuments.Include(d => d.Loan).ToListAsync();
                return Ok(documents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loan documents");
                return StatusCode(500, new { message = "Error retrieving loan documents", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LoanDocument>> GetLoanDocument(Guid id)
        {
            try
            {
                var document = await _context.LoanDocuments.Include(d => d.Loan).FirstOrDefaultAsync(d => d.Id == id);
                if (document == null)
                    return NotFound(new { message = "Loan document not found" });
                return Ok(document);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loan document {DocumentId}", id);
                return StatusCode(500, new { message = "Error retrieving loan document", error = ex.Message });
            }
        }

        [HttpGet("loan/{loanId}")]
        public async Task<ActionResult<IEnumerable<LoanDocument>>> GetLoanDocumentsByLoanId(Guid loanId)
        {
            try
            {
                var documents = await _context.LoanDocuments
                    .Where(d => d.LoanId == loanId)
                    .ToListAsync();
                return Ok(documents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loan documents for loan {LoanId}", loanId);
                return StatusCode(500, new { message = "Error retrieving loan documents", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<LoanDocument>> CreateLoanDocument([FromBody] LoanDocument document)
        {
            try
            {
                _context.LoanDocuments.Add(document);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetLoanDocument), new { id = document.Id }, document);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating loan document");
                return StatusCode(500, new { message = "Error creating loan document", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<LoanDocument>> UpdateLoanDocument(Guid id, [FromBody] LoanDocument document)
        {
            try
            {
                var existingDocument = await _context.LoanDocuments.FindAsync(id);
                if (existingDocument == null)
                    return NotFound(new { message = "Loan document not found" });

                existingDocument.FileUrl = document.FileUrl;
                existingDocument.DocumentType = document.DocumentType;

                _context.LoanDocuments.Update(existingDocument);
                await _context.SaveChangesAsync();
                return Ok(existingDocument);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating loan document {DocumentId}", id);
                return StatusCode(500, new { message = "Error updating loan document", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteLoanDocument(Guid id)
        {
            try
            {
                var document = await _context.LoanDocuments.FindAsync(id);
                if (document == null)
                    return NotFound(new { message = "Loan document not found" });

                _context.LoanDocuments.Remove(document);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting loan document {DocumentId}", id);
                return StatusCode(500, new { message = "Error deleting loan document", error = ex.Message });
            }
        }
    }
}
