namespace InclusiveFinanceApp.Common.Models
{
    public class PaymentTransaction
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public decimal? Amount { get; set; }
        public string? TransactionType { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }
    }
}
