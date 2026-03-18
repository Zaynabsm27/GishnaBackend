using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Web;
using InclusiveFinanceApp.Common.Models;

namespace InclusiveFinanceApp.Api.Services
{
    public interface ISupabaseService
    {
        Task<List<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(Guid id);
        Task<UserDto> CreateUserAsync(CreateUserRequest request);
        Task<bool> UpdateUserAsync(Guid id, UpdateUserRequest request);
        Task<bool> DeleteUserAsync(Guid id);
        Task<UserDto?> GetUserByEmailAsync(string email);

        Task<FinancialProfileDto?> GetFinancialProfileByUserIdAsync(Guid userId);
        Task<FinancialProfileDto> CreateFinancialProfileAsync(FinancialProfileRequest request);
        Task<FinancialProfileDto> UpdateFinancialProfileAsync(Guid userId, FinancialProfileRequest request);
        Task DeleteFinancialProfileAsync(Guid userId);

    }

    public class SupabaseService : ISupabaseService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _supabaseUrl;
        private readonly string _anonKey;

        public SupabaseService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _supabaseUrl = configuration["Supabase:Url"] ?? throw new Exception("Supabase URL not configured");
            _anonKey = configuration["Supabase:AnonKey"] ?? throw new Exception("Supabase Anon Key not configured");
        }

        private void AddHeaders()
        {
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_anonKey}");
            _httpClient.DefaultRequestHeaders.Add("apikey", _anonKey);
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            try
            {
                AddHeaders();
                var response = await _httpClient.GetAsync($"{_supabaseUrl}/rest/v1/users?select=id,full_name,email,password_hash,created_at,last_login");
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var users = JsonSerializer.Deserialize<List<UserDto>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return users ?? new List<UserDto>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving users from Supabase: {ex.Message}", ex);
            }
        }

        public async Task<UserDto?> GetUserByIdAsync(Guid id)
        {
            try
            {
                AddHeaders();
                var response = await _httpClient.GetAsync($"{_supabaseUrl}/rest/v1/users?id=eq.{id}&select=id,full_name,email,password_hash,created_at,last_login");
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var users = JsonSerializer.Deserialize<List<UserDto>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return users?.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving user from Supabase: {ex.Message}", ex);
            }
        }

        public async Task<UserDto?> GetUserByEmailAsync(string email)
        {
            try
            {
                AddHeaders();
                var encodedEmail = HttpUtility.UrlEncode(email);
                var response = await _httpClient.GetAsync($"{_supabaseUrl}/rest/v1/users?email=eq.{encodedEmail}&select=id,full_name,email,password_hash,created_at,last_login");
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var users = JsonSerializer.Deserialize<List<UserDto>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return users?.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving user by email from Supabase: {ex.Message}", ex);
            }
        }

        public async Task<UserDto> CreateUserAsync(CreateUserRequest request)
        {
            try
            {
                AddHeaders();

                // Tell Supabase to return inserted row
                _httpClient.DefaultRequestHeaders.Add("Prefer", "return=representation");

                var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

                var user = new
                {
                    full_name = request.FullName,
                    email = request.Email.Trim().ToLower(),
                    password_hash = passwordHash,
                    created_at = DateTime.UtcNow,
                    last_login = DateTime.UtcNow
                };

                var json = JsonSerializer.Serialize(user);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_supabaseUrl}/rest/v1/users", content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var users = JsonSerializer.Deserialize<List<UserDto>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                var createdUser = users?.FirstOrDefault();

                if (createdUser == null)
                    throw new Exception("User creation returned no data from Supabase");

                return createdUser;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating user in Supabase: {ex.Message}", ex);
            }
        }

        public async Task<bool> UpdateUserAsync(Guid id, UpdateUserRequest request)
        {
            AddHeaders();
            var user = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(request.FullName))
                user["full_name"] = request.FullName;

            if (!string.IsNullOrWhiteSpace(request.Email))
                user["email"] = request.Email;

            if (!string.IsNullOrWhiteSpace(request.Password))
                user["password_hash"] = BCrypt.Net.BCrypt.HashPassword(request.Password);

            if (user.Count == 0)
                throw new Exception("At least one field (FullName, Email, or Password) must be provided for update");

            var json = JsonSerializer.Serialize(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PatchAsync($"{_supabaseUrl}/rest/v1/users?id=eq.{id}", content);
            response.EnsureSuccessStatusCode();

            return true;
        }

        public async Task<bool> DeleteUserAsync(Guid id)
        {
            try
            {
                AddHeaders();
                var response = await _httpClient.DeleteAsync($"{_supabaseUrl}/rest/v1/users?id=eq.{id}");
                response.EnsureSuccessStatusCode();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting user from Supabase: {ex.Message}", ex);
            }
        }

        public async Task<FinancialProfileDto?> GetFinancialProfileByUserIdAsync(Guid userId)
        {
            AddHeaders();
            var response = await _httpClient.GetAsync($"{_supabaseUrl}/rest/v1/financial_profiles?user_id=eq.{userId}");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<FinancialProfileDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })?.FirstOrDefault();
        }

        public async Task<FinancialProfileDto> CreateFinancialProfileAsync(FinancialProfileRequest request)
        {
            AddHeaders();
            _httpClient.DefaultRequestHeaders.Add("Prefer", "return=representation");
            request.Id = Guid.NewGuid();
            request.CreatedAt = DateTime.UtcNow;
            request.UpdatedAt = DateTime.UtcNow;
            var json = JsonSerializer.Serialize(new
            {
                id = request.Id,
                user_id = request.UserId,
                monthly_income = request.MonthlyIncome,
                monthly_expenses = request.MonthlyExpenses,
                employment_status = request.EmploymentStatus,
                dependents = request.Dependents,
                risk_tolerance = request.RiskTolerance,
                savings_goal = request.SavingsGoal,
                savings_target_date = request.SavingsTargetDate,
                created_at = request.CreatedAt,
                updated_at = request.UpdatedAt
            });
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_supabaseUrl}/rest/v1/financial_profiles", content);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<FinancialProfileDto>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!.First();
        }

        public async Task<FinancialProfileDto> UpdateFinancialProfileAsync(Guid userId, FinancialProfileRequest request)
        {
            AddHeaders();
            _httpClient.DefaultRequestHeaders.Add("Prefer", "return=representation");
            request.UpdatedAt = DateTime.UtcNow;
            var json = JsonSerializer.Serialize(new
            {
                monthly_income = request.MonthlyIncome,
                monthly_expenses = request.MonthlyExpenses,
                employment_status = request.EmploymentStatus,
                dependents = request.Dependents,
                risk_tolerance = request.RiskTolerance,
                savings_goal = request.SavingsGoal,
                savings_target_date = request.SavingsTargetDate,
                updated_at = request.UpdatedAt
            });
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PatchAsync($"{_supabaseUrl}/rest/v1/financial_profiles?user_id=eq.{userId}", content);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<FinancialProfileDto>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!.First();
        }

        public async Task DeleteFinancialProfileAsync(Guid userId)
        {
            AddHeaders();
            var response = await _httpClient.DeleteAsync($"{_supabaseUrl}/rest/v1/financial_profiles?user_id=eq.{userId}");
            response.EnsureSuccessStatusCode();
        }

    }

    public class CreateUserRequest
    {
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
    }

    public class UpdateUserRequest
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
    }

    public class UserDto
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }
        [JsonPropertyName("full_name")]
        public string? FullName { get; set; }
        [JsonPropertyName("email")]
        public string? Email { get; set; }
        [JsonPropertyName("password_hash")]
        public string? PasswordHash { get; set; }
        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }
        [JsonPropertyName("last_login")]
        public DateTime LastLogin { get; set; }
    }

    public class FinancialProfileDto { 
        [JsonPropertyName("id")]
        public Guid Id { get; set; } 
        [JsonPropertyName("user_id")]
        public Guid UserId { get; set; } 
        [JsonPropertyName("monthly_income")]
        public decimal MonthlyIncome { get; set; } 
        [JsonPropertyName("monthly_expenses")]
        public decimal MonthlyExpenses { get; set; } 
        [JsonPropertyName("employment_status")]
        public string EmploymentStatus { get; set; } = ""; 
        [JsonPropertyName("dependents")]
        public int Dependents { get; set; } 
        [JsonPropertyName("risk_tolerance")]
        public string RiskTolerance { get; set; } = "moderate"; 
        [JsonPropertyName("savings_goal")]
        public decimal SavingsGoal { get; set; } 
        [JsonPropertyName("savings_target_date")]
        public DateTime? SavingsTargetDate { get; set; } 
        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; } 
        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt { get; set; } 
    }
    public class FinancialProfileRequest { 
        [JsonPropertyName("user_id")]
        public Guid UserId { get; set; } 
        [JsonPropertyName("id")]
        public Guid Id { get; set; } 
        [JsonPropertyName("monthly_income")]
        public decimal MonthlyIncome { get; set; } 
        [JsonPropertyName("monthly_expenses")]
        public decimal MonthlyExpenses { get; set; } 
        [JsonPropertyName("employment_status")]
        public string EmploymentStatus { get; set; } = ""; 
        [JsonPropertyName("dependents")]
        public int Dependents { get; set; } 
        [JsonPropertyName("risk_tolerance")]
        public string RiskTolerance { get; set; } = "moderate"; 
        [JsonPropertyName("savings_goal")]
        public decimal SavingsGoal { get; set; } 
        [JsonPropertyName("savings_target_date")]
        public DateTime? SavingsTargetDate { get; set; } 
        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; } 
        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt { get; set; } 
    }


}
