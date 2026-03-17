using InclusiveFinanceApp.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InclusiveFinanceApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ISupabaseService _supabaseService;
        private readonly IJwtTokenService _jwtService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            ISupabaseService supabaseService,
            IJwtTokenService jwtService,
            ILogger<AuthController> logger)
        {
            _supabaseService = supabaseService;
            _jwtService = jwtService;
            _logger = logger;
        }

        // ==========================
        // REGISTER
        // ==========================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Email) ||
                    string.IsNullOrWhiteSpace(request.Password))
                    return BadRequest(new { message = "Email and password are required" });

                var normalizedEmail = request.Email.Trim().ToLower();

                var existingUser =
                    await _supabaseService.GetUserByEmailAsync(normalizedEmail);

                if (existingUser != null)
                    return BadRequest(new { message = "Email already in use" });

                var userRequest = new CreateUserRequest
                {
                    FullName = request.FullName,
                    Email = normalizedEmail,
                    Password = request.Password
                };

                var user = await _supabaseService.CreateUserAsync(userRequest);

                if (string.IsNullOrWhiteSpace(user.PasswordHash))
                {
                    _logger.LogError("Password hash missing after registration.");
                    return StatusCode(500, new { message = "Server error creating user" });
                }

                var token = _jwtService.GenerateToken(user.Id, user.Email ?? "");

                return Ok(new
                {
                    userId = user.Id,
                    token,
                    message = "User registered successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Registration failed");
                return StatusCode(500,
                    new { message = "Server error during registration" });
            }
        }

        // ==========================
        // LOGIN
        // ==========================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Email) ||
                    string.IsNullOrWhiteSpace(request.Password))
                    return BadRequest(new { message = "Email and password are required" });

                var normalizedEmail = request.Email.Trim().ToLower();

                var user = await _supabaseService.GetUserByEmailAsync(normalizedEmail);

                if (user == null)
                {
                    _logger.LogWarning("Login failed - user not found: {Email}", normalizedEmail);
                    return Unauthorized(new { message = "Invalid email or password" });
                }

                // If password hash is missing, hash the provided password and update Supabase
                if (string.IsNullOrWhiteSpace(user.PasswordHash))
                {
                    _logger.LogInformation("Password hash missing for {Email}, creating new hash.", normalizedEmail);

                    var newHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
                    user.PasswordHash = newHash;

                    // Update Supabase with the new hash
                    await _supabaseService.UpdateUserAsync(user.Id, new UpdateUserRequest { Password = request.Password });
                }

                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

                if (!isPasswordValid)
                {
                    _logger.LogWarning("Login failed - invalid password for: {Email}", normalizedEmail);
                    return Unauthorized(new { message = "Invalid email or password" });
                }

                var token = _jwtService.GenerateToken(user.Id, user.Email ?? "");

                return Ok(new
                {
                    userId = user.Id,
                    token
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed");
                return StatusCode(500, new { message = "Server error during login" });
            }
        }

    }
    //DTO
    public record RegisterRequest(string FullName, string Email, string Password);
    public record LoginRequest(string Email, string Password);
}
