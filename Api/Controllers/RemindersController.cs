using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RemindersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RemindersController> _logger;

        public RemindersController(AppDbContext context, ILogger<RemindersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Reminder>>> GetReminders()
        {
            try
            {
                var reminders = await _context.Reminders.Include(r => r.User).ToListAsync();
                return Ok(reminders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving reminders");
                return StatusCode(500, new { message = "Error retrieving reminders", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Reminder>> GetReminder(Guid id)
        {
            try
            {
                var reminder = await _context.Reminders.Include(r => r.User).FirstOrDefaultAsync(r => r.Id == id);
                if (reminder == null)
                    return NotFound(new { message = "Reminder not found" });
                return Ok(reminder);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving reminder {ReminderId}", id);
                return StatusCode(500, new { message = "Error retrieving reminder", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Reminder>>> GetRemindersByUserId(Guid userId)
        {
            try
            {
                var reminders = await _context.Reminders
                    .Where(r => r.UserId == userId)
                    .OrderBy(r => r.RemindAt)
                    .ToListAsync();
                return Ok(reminders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving reminders for user {UserId}", userId);
                return StatusCode(500, new { message = "Error retrieving reminders", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Reminder>> CreateReminder([FromBody] Reminder reminder)
        {
            try
            {
                _context.Reminders.Add(reminder);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetReminder), new { id = reminder.Id }, reminder);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating reminder");
                return StatusCode(500, new { message = "Error creating reminder", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Reminder>> UpdateReminder(Guid id, [FromBody] Reminder reminder)
        {
            try
            {
                var existingReminder = await _context.Reminders.FindAsync(id);
                if (existingReminder == null)
                    return NotFound(new { message = "Reminder not found" });

                existingReminder.Message = reminder.Message;
                existingReminder.RemindAt = reminder.RemindAt;
                existingReminder.IsSent = reminder.IsSent;

                _context.Reminders.Update(existingReminder);
                await _context.SaveChangesAsync();
                return Ok(existingReminder);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating reminder {ReminderId}", id);
                return StatusCode(500, new { message = "Error updating reminder", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteReminder(Guid id)
        {
            try
            {
                var reminder = await _context.Reminders.FindAsync(id);
                if (reminder == null)
                    return NotFound(new { message = "Reminder not found" });

                _context.Reminders.Remove(reminder);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting reminder {ReminderId}", id);
                return StatusCode(500, new { message = "Error deleting reminder", error = ex.Message });
            }
        }
    }
}
