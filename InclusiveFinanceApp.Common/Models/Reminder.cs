namespace InclusiveFinanceApp.Common.Models
{
    public class Reminder
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? Message { get; set; }
        public DateTime RemindAt { get; set; }
        public bool IsSent { get; set; } = false;

        // Navigation
        public User? User { get; set; }
    }
}
