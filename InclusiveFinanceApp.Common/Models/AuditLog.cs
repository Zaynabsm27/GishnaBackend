namespace InclusiveFinanceApp.Common.Models
{
    public class AuditLog
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public required string Action { get; set; }
        public string? Entity { get; set; }
        public Guid? EntityId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }
    }
}
