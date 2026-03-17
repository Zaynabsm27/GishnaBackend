namespace InclusiveFinanceApp.Common.Models
{
    public class LoanStatusHistory
    {
        public Guid Id { get; set; }
        public Guid LoanId { get; set; }
        public required string Status { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Loan? Loan { get; set; }
    }
}
