using InclusiveFinanceApp.Api.Services;
using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Common.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionCategoriesController : ControllerBase
    {
        private readonly ITransactionCategoryService _categoryService;
        private readonly ILogger<TransactionCategoriesController> _logger;

        public TransactionCategoriesController(
            ITransactionCategoryService categoryService,
            ILogger<TransactionCategoriesController> logger)
        {
            _categoryService = categoryService;
            _logger = logger;
        }

        // GET: api/TransactionCategories
        [HttpGet]
        public async Task<ActionResult<List<TransactionCategoryDto>>> GetAllCategories()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            var dtos = categories.Select(c => new TransactionCategoryDto
            {
                Id = c.Id,
                Name = c.Name
            }).ToList();
            return Ok(dtos);
        }

        // GET: api/TransactionCategories/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<TransactionCategoryDto>> GetCategory(Guid id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null) return NotFound();

            var dto = new TransactionCategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };
            return Ok(dto);
        }

        // POST: api/TransactionCategories
        [HttpPost]
        public async Task<ActionResult<TransactionCategoryDto>> CreateCategory([FromBody] TransactionCategoryDto dto)
        {
            var category = new TransactionCategory
            {
                Name = dto.Name
            };

            var created = await _categoryService.CreateCategoryAsync(category);

            var createdDto = new TransactionCategoryDto
            {
                Id = created.Id,
                Name = created.Name
            };

            return CreatedAtAction(nameof(GetCategory), new { id = createdDto.Id }, createdDto);
        }

        // PUT: api/TransactionCategories/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] TransactionCategoryDto dto)
        {
            var category = new TransactionCategory
            {
                Name = dto.Name
            };

            var updated = await _categoryService.UpdateCategoryAsync(id, category);
            if (!updated) return NotFound();

            return NoContent();
        }

        // DELETE: api/TransactionCategories/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            var deleted = await _categoryService.DeleteCategoryAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}