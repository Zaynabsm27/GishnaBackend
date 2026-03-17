namespace InclusiveFinanceApp.Common.Models
{
    public class Transaction
    {
        public Guid Id { get; set; }

        public Guid WalletId { get; set; }

        public Guid? CategoryId { get; set; }

        public required string Type { get; set; }   

        public decimal Amount { get; set; }

        public string? Description { get; set; }

        public string Status { get; set; } = "completed";

        public DateTime TransactionDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Wallet? Wallet { get; set; }

        public TransactionCategory? Category { get; set; }
    }
}