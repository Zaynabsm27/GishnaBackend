using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InclusiveFinanceApp.Common.Models
{
    [Table("financial_profiles")]
    public class FinancialProfile
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Required]
        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("monthly_income", TypeName = "numeric(18,2)")]
        public decimal? MonthlyIncome { get; set; }

        [Column("monthly_expenses", TypeName = "numeric(18,2)")]
        public decimal? MonthlyExpenses { get; set; }

        [Column("employment_status")]
        public string? EmploymentStatus { get; set; }

        [Column("dependents")]
        public int? Dependents { get; set; }

        [Column("risk_tolerance")]
        public string? RiskTolerance { get; set; }

        [Column("savings_goal", TypeName = "numeric(18,2)")]
        public decimal? SavingsGoal { get; set; }

        [Column("savings_target_date", TypeName = "date")]
        public DateTime? SavingsTargetDate { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        public User? User { get; set; }
    }
}