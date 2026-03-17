namespace InclusiveFinanceApp.Common.Models
{
    public class UserRole
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }
        public Role? Role { get; set; }
    }
}
