namespace InclusiveFinanceApp.Common.Models
{
    public class LoanDocument
    {
        public Guid Id { get; set; }
        public Guid LoanId { get; set; }
        public required string FileUrl { get; set; }
        public string? DocumentType { get; set; } // 'ID', 'payslip', etc.
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Loan? Loan { get; set; }
    }
}
