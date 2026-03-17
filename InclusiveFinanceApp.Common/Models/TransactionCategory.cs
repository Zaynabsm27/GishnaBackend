namespace InclusiveFinanceApp.Common.Models
{
    public class TransactionCategory
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }

        // Navigation
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
