namespace InclusiveFinanceApp.Common.Models
{
    public class AiProfile
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public decimal? RiskScore { get; set; }
        public string? BehaviorClass { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }
    }
}
