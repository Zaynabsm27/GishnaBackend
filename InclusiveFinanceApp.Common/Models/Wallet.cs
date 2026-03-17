namespace InclusiveFinanceApp.Common.Models
{
    public class Wallet
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public decimal Balance { get; set; } = 0;
        public string Currency { get; set; } = "MUR";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public decimal MonthlyBudget { get; set; }

        // Navigation
        public User? User { get; set; }
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
