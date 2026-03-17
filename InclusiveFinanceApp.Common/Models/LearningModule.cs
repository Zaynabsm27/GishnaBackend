namespace InclusiveFinanceApp.Common.Models
{
    public class LearningModule
    {
        public Guid Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<LearningProgress> LearningProgresses { get; set; } = new List<LearningProgress>();
    }
}
