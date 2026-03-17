namespace InclusiveFinanceApp.Common.Models
{
    public class InsuranceDocument
    {
        public Guid Id { get; set; }
        public Guid InsuranceId { get; set; }
        public required string FileUrl { get; set; }
        public string? DocumentType { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Insurance? Insurance { get; set; }
    }
}
