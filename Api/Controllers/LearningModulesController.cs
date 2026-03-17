using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LearningModulesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LearningModulesController> _logger;

        public LearningModulesController(AppDbContext context, ILogger<LearningModulesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LearningModule>>> GetLearningModules()
        {
            try
            {
                var modules = await _context.LearningModules.Include(m => m.LearningProgresses).ToListAsync();
                return Ok(modules);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving learning modules");
                return StatusCode(500, new { message = "Error retrieving learning modules", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LearningModule>> GetLearningModule(Guid id)
        {
            try
            {
                var module = await _context.LearningModules.Include(m => m.LearningProgresses).FirstOrDefaultAsync(m => m.Id == id);
                if (module == null)
                    return NotFound(new { message = "Learning module not found" });
                return Ok(module);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving learning module {ModuleId}", id);
                return StatusCode(500, new { message = "Error retrieving learning module", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<LearningModule>> CreateLearningModule([FromBody] LearningModule module)
        {
            try
            {
                _context.LearningModules.Add(module);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetLearningModule), new { id = module.Id }, module);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating learning module");
                return StatusCode(500, new { message = "Error creating learning module", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<LearningModule>> UpdateLearningModule(Guid id, [FromBody] LearningModule module)
        {
            try
            {
                var existingModule = await _context.LearningModules.FindAsync(id);
                if (existingModule == null)
                    return NotFound(new { message = "Learning module not found" });

                existingModule.Title = module.Title;
                existingModule.Description = module.Description;

                _context.LearningModules.Update(existingModule);
                await _context.SaveChangesAsync();
                return Ok(existingModule);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating learning module {ModuleId}", id);
                return StatusCode(500, new { message = "Error updating learning module", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteLearningModule(Guid id)
        {
            try
            {
                var module = await _context.LearningModules.FindAsync(id);
                if (module == null)
                    return NotFound(new { message = "Learning module not found" });

                _context.LearningModules.Remove(module);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting learning module {ModuleId}", id);
                return StatusCode(500, new { message = "Error deleting learning module", error = ex.Message });
            }
        }
    }
}
