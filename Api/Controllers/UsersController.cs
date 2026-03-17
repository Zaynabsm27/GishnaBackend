using InclusiveFinanceApp.Api.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly ISupabaseService _supabaseService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(ISupabaseService supabaseService, ILogger<UsersController> logger)
        {
            _supabaseService = supabaseService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
        {
            try
            {
                var users = await _supabaseService.GetAllUsersAsync();
                _logger.LogInformation("Retrieved {UserCount} users", users.Count);
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users");
                return StatusCode(500, new { message = "Error retrieving users", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUser(Guid id)
        {
            try
            {
                var user = await _supabaseService.GetUserByIdAsync(id);
                if (user == null)
                {
                    _logger.LogWarning("User with ID {UserId} not found", id);
                    return NotFound(new { message = "User not found" });
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user {UserId}", id);
                return StatusCode(500, new { message = "Error retrieving user", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<UserDto>> CreateUser([FromBody] CreateUserRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.FullName) ||
                    string.IsNullOrWhiteSpace(request.Email) ||
                    string.IsNullOrWhiteSpace(request.Password))
                {
                    return BadRequest(new { message = "FullName, Email, and Password are required" });
                }

                var existingUser = await _supabaseService.GetUserByEmailAsync(request.Email);
                if (existingUser != null)
                    return BadRequest(new { message = "Email already exists" });

                var user = await _supabaseService.CreateUserAsync(request);
                _logger.LogInformation("User {Email} created successfully", user.Email);

                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                return StatusCode(500, new { message = "Error creating user", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserDto>> UpdateUser(Guid id, [FromBody] UpdateUserRequest request)
        {
            try
            {
                var user = await _supabaseService.GetUserByIdAsync(id);
                if (user == null) return NotFound(new { message = "User not found" });

                if (!string.IsNullOrWhiteSpace(request.Email) && request.Email != user.Email)
                {
                    var existingUser = await _supabaseService.GetUserByEmailAsync(request.Email);
                    if (existingUser != null) return BadRequest(new { message = "Email already exists" });
                }

                await _supabaseService.UpdateUserAsync(id, request);
                var updatedUser = await _supabaseService.GetUserByIdAsync(id);

                _logger.LogInformation("User {UserId} updated successfully", id);
                return Ok(updatedUser);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user {UserId}", id);
                return StatusCode(500, new { message = "Error updating user", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUser(Guid id)
        {
            try
            {
                var user = await _supabaseService.GetUserByIdAsync(id);
                if (user == null) return NotFound(new { message = "User not found" });

                await _supabaseService.DeleteUserAsync(id);
                _logger.LogInformation("User {UserId} deleted successfully", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserId}", id);
                return StatusCode(500, new { message = "Error deleting user", error = ex.Message });
            }
        }
    }
}
