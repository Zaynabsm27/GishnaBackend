namespace InclusiveFinanceApp.Common.Models
{
    public class SystemSetting
    {
        public Guid Id { get; set; }
        public required string Key { get; set; }
        public string? Value { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
