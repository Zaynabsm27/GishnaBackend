namespace InclusiveFinanceApp.Common.Models
{
    public class Loan
    {
        public Guid Id { get; set; }

        public Guid? UserId { get; set; }

        public string? Name { get; set; }

        public string? Provider { get; set; }

        public decimal Amount { get; set; }

        public decimal? RemainingBalance { get; set; }

        public decimal? InterestRate { get; set; }

        public decimal? MonthlyPayment { get; set; }

        public DateOnly? NextPaymentDate { get; set; }

        public int Progress { get; set; }

        public string? Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        // Navigation
        public User? User { get; set; }

        public ICollection<LoanDocument> LoanDocuments { get; set; } = new List<LoanDocument>();

        public ICollection<LoanStatusHistory> StatusHistory { get; set; } = new List<LoanStatusHistory>();
    }
}