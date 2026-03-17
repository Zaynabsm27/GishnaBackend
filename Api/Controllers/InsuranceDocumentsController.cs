using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InsuranceDocumentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<InsuranceDocumentsController> _logger;

        public InsuranceDocumentsController(AppDbContext context, ILogger<InsuranceDocumentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InsuranceDocument>>> GetInsuranceDocuments()
        {
            try
            {
                var documents = await _context.InsuranceDocuments.Include(d => d.Insurance).ToListAsync();
                return Ok(documents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurance documents");
                return StatusCode(500, new { message = "Error retrieving insurance documents", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InsuranceDocument>> GetInsuranceDocument(Guid id)
        {
            try
            {
                var document = await _context.InsuranceDocuments.Include(d => d.Insurance).FirstOrDefaultAsync(d => d.Id == id);
                if (document == null)
                    return NotFound(new { message = "Insurance document not found" });
                return Ok(document);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurance document {DocumentId}", id);
                return StatusCode(500, new { message = "Error retrieving insurance document", error = ex.Message });
            }
        }

        [HttpGet("insurance/{insuranceId}")]
        public async Task<ActionResult<IEnumerable<InsuranceDocument>>> GetInsuranceDocumentsByInsuranceId(Guid insuranceId)
        {
            try
            {
                var documents = await _context.InsuranceDocuments
                    .Where(d => d.InsuranceId == insuranceId)
                    .ToListAsync();
                return Ok(documents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurance documents for insurance {InsuranceId}", insuranceId);
                return StatusCode(500, new { message = "Error retrieving insurance documents", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<InsuranceDocument>> CreateInsuranceDocument([FromBody] InsuranceDocument document)
        {
            try
            {
                _context.InsuranceDocuments.Add(document);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetInsuranceDocument), new { id = document.Id }, document);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating insurance document");
                return StatusCode(500, new { message = "Error creating insurance document", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<InsuranceDocument>> UpdateInsuranceDocument(Guid id, [FromBody] InsuranceDocument document)
        {
            try
            {
                var existingDocument = await _context.InsuranceDocuments.FindAsync(id);
                if (existingDocument == null)
                    return NotFound(new { message = "Insurance document not found" });

                existingDocument.FileUrl = document.FileUrl;
                existingDocument.DocumentType = document.DocumentType;

                _context.InsuranceDocuments.Update(existingDocument);
                await _context.SaveChangesAsync();
                return Ok(existingDocument);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating insurance document {DocumentId}", id);
                return StatusCode(500, new { message = "Error updating insurance document", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteInsuranceDocument(Guid id)
        {
            try
            {
                var document = await _context.InsuranceDocuments.FindAsync(id);
                if (document == null)
                    return NotFound(new { message = "Insurance document not found" });

                _context.InsuranceDocuments.Remove(document);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting insurance document {DocumentId}", id);
                return StatusCode(500, new { message = "Error deleting insurance document", error = ex.Message });
            }
        }
    }
}
