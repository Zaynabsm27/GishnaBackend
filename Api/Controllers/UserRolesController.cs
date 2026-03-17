using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserRolesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<UserRolesController> _logger;

        public UserRolesController(AppDbContext context, ILogger<UserRolesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserRole>>> GetUserRoles()
        {
            try
            {
                var userRoles = await _context.UserRoles.Include(ur => ur.User).Include(ur => ur.Role).ToListAsync();
                return Ok(userRoles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user roles");
                return StatusCode(500, new { message = "Error retrieving user roles", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserRole>> GetUserRole(Guid id)
        {
            try
            {
                var userRole = await _context.UserRoles.Include(ur => ur.User).Include(ur => ur.Role).FirstOrDefaultAsync(ur => ur.Id == id);
                if (userRole == null)
                    return NotFound(new { message = "User role not found" });
                return Ok(userRole);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user role {UserRoleId}", id);
                return StatusCode(500, new { message = "Error retrieving user role", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<UserRole>>> GetUserRolesByUserId(Guid userId)
        {
            try
            {
                var userRoles = await _context.UserRoles
                    .Where(ur => ur.UserId == userId)
                    .Include(ur => ur.Role)
                    .ToListAsync();
                return Ok(userRoles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user roles for user {UserId}", userId);
                return StatusCode(500, new { message = "Error retrieving user roles", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<UserRole>> CreateUserRole([FromBody] UserRole userRole)
        {
            try
            {
                _context.UserRoles.Add(userRole);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetUserRole), new { id = userRole.Id }, userRole);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user role");
                return StatusCode(500, new { message = "Error creating user role", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUserRole(Guid id)
        {
            try
            {
                var userRole = await _context.UserRoles.FindAsync(id);
                if (userRole == null)
                    return NotFound(new { message = "User role not found" });

                _context.UserRoles.Remove(userRole);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user role {UserRoleId}", id);
                return StatusCode(500, new { message = "Error deleting user role", error = ex.Message });
            }
        }
    }
}
