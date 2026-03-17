namespace InclusiveFinanceApp.Common.Models
{
    public class LoginAttempt
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public bool Success { get; set; }
        public string? IpAddress { get; set; }
        public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }
    }
}
