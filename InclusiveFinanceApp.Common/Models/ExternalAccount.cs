namespace InclusiveFinanceApp.Common.Models
{
    public class ExternalAccount
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? BankName { get; set; }
        public string? AccountNumber { get; set; }
        public string? AccountType { get; set; }
        public DateTime LinkedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }
    }
}
