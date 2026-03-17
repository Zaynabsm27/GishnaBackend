namespace InclusiveFinanceApp.Common.Models
{
    public class Consent
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public string? ConsentType { get; set; }
        public bool ConsentGiven { get; set; } = false;
        public DateTime GivenAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }
    }
}
