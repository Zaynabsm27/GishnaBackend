namespace InclusiveFinanceApp.Common.Models
{
    public class Insurance
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        // Core Policy Info
        public required string PolicyNumber { get; set; }
        public decimal? Premium { get; set; }
        public decimal? Coverage { get; set; }              // Total coverage amount
        public string Type { get; set; } = "Unknown";       // health, life, auto, home
        public string Provider { get; set; } = "Default Provider";
        public string? Beneficiaries { get; set; }         // Comma-separated names or JSON string

        // Dates
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation (optional for simulation)
        public User? User { get; set; }
        public ICollection<InsuranceDocument> InsuranceDocuments { get; set; } = new List<InsuranceDocument>();
        public ICollection<InsurancePayment> InsurancePayments { get; set; } = new List<InsurancePayment>();
    }
}