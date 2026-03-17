using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SystemSettingsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<SystemSettingsController> _logger;

        public SystemSettingsController(AppDbContext context, ILogger<SystemSettingsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SystemSetting>>> GetSystemSettings()
        {
            try
            {
                var settings = await _context.SystemSettings.ToListAsync();
                return Ok(settings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving system settings");
                return StatusCode(500, new { message = "Error retrieving system settings", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SystemSetting>> GetSystemSetting(Guid id)
        {
            try
            {
                var setting = await _context.SystemSettings.FindAsync(id);
                if (setting == null)
                    return NotFound(new { message = "System setting not found" });
                return Ok(setting);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving system setting {SettingId}", id);
                return StatusCode(500, new { message = "Error retrieving system setting", error = ex.Message });
            }
        }

        [HttpGet("key/{key}")]
        public async Task<ActionResult<SystemSetting>> GetSystemSettingByKey(string key)
        {
            try
            {
                var setting = await _context.SystemSettings
                    .FirstOrDefaultAsync(s => s.Key == key);
                if (setting == null)
                    return NotFound(new { message = "System setting not found" });
                return Ok(setting);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving system setting with key {Key}", key);
                return StatusCode(500, new { message = "Error retrieving system setting", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<SystemSetting>> CreateSystemSetting([FromBody] SystemSetting setting)
        {
            try
            {
                _context.SystemSettings.Add(setting);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetSystemSetting), new { id = setting.Id }, setting);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating system setting");
                return StatusCode(500, new { message = "Error creating system setting", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<SystemSetting>> UpdateSystemSetting(Guid id, [FromBody] SystemSetting setting)
        {
            try
            {
                var existingSetting = await _context.SystemSettings.FindAsync(id);
                if (existingSetting == null)
                    return NotFound(new { message = "System setting not found" });

                existingSetting.Key = setting.Key;
                existingSetting.Value = setting.Value;
                existingSetting.UpdatedAt = DateTime.UtcNow;

                _context.SystemSettings.Update(existingSetting);
                await _context.SaveChangesAsync();
                return Ok(existingSetting);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating system setting {SettingId}", id);
                return StatusCode(500, new { message = "Error updating system setting", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSystemSetting(Guid id)
        {
            try
            {
                var setting = await _context.SystemSettings.FindAsync(id);
                if (setting == null)
                    return NotFound(new { message = "System setting not found" });

                _context.SystemSettings.Remove(setting);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting system setting {SettingId}", id);
                return StatusCode(500, new { message = "Error deleting system setting", error = ex.Message });
            }
        }
    }
}
