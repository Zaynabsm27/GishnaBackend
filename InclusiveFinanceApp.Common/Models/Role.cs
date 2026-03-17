namespace InclusiveFinanceApp.Common.Models
{
    public class Role
    {
        public Guid Id { get; set; }
        public required string Name { get; set; } // 'Customer', 'Admin', 'Loan Officer', 'Insurance Agent'
        
        // Navigation
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
