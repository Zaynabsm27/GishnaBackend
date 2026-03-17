using System;

namespace InclusiveFinanceApp.Common.Models
{
    public class UpdateFinancialProfileRequest
    {
        public decimal? MonthlyIncome { get; set; }
        public decimal? MonthlyExpenses { get; set; }
        public string? EmploymentStatus { get; set; }
        public int? Dependents { get; set; }
        public string? RiskTolerance { get; set; }
        public decimal? SavingsGoal { get; set; }
        public DateTime? SavingsTargetDate { get; set; }
    }
}