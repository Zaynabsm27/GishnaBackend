namespace InclusiveFinanceApp.Common.Models
{
    public class InsurancePayment
    {
        public Guid Id { get; set; }
        public Guid InsuranceId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Insurance? Insurance { get; set; }
    }
}
