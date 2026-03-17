namespace InclusiveFinanceApp.Common.Models
{
    public class RecommendationLog
    {
        public Guid Id { get; set; }
        public Guid RecommendationId { get; set; }
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Recommendation? Recommendation { get; set; }
    }
}
