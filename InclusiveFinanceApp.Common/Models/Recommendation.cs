namespace InclusiveFinanceApp.Common.Models
{
    public class Recommendation
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public string? RecommendationType { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }
        public ICollection<RecommendationLog> RecommendationLogs { get; set; } = new List<RecommendationLog>();
    }
}
