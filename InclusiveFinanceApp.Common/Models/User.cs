namespace InclusiveFinanceApp.Common.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastLogin { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public ICollection<Wallet> Wallets { get; set; } = new List<Wallet>();
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
        public ICollection<Insurance> Insurances { get; set; } = new List<Insurance>();
        public AiProfile? AiProfile { get; set; }
        public ICollection<Recommendation> Recommendations { get; set; } = new List<Recommendation>();
        public ICollection<LearningProgress> LearningProgresses { get; set; } = new List<LearningProgress>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
        public ICollection<LoginAttempt> LoginAttempts { get; set; } = new List<LoginAttempt>();
        public ICollection<Consent> Consents { get; set; } = new List<Consent>();
        public ICollection<ExternalAccount> ExternalAccounts { get; set; } = new List<ExternalAccount>();
        public ICollection<PaymentTransaction> PaymentTransactions { get; set; } = new List<PaymentTransaction>();
    }
}
