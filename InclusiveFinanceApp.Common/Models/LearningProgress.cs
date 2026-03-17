namespace InclusiveFinanceApp.Common.Models
{
    public class LearningProgress
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid ModuleId { get; set; }
        public decimal Progress { get; set; } = 0; // percentage
        public bool Completed { get; set; } = false;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }
        public LearningModule? Module { get; set; }
    }
}
