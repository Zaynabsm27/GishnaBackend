using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace InclusiveFinanceApp.Common.Models.DTOs
{
    

    // ROLES
    public class RoleDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
    }

    public class UserRoleDto
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
    }

    // WALLET
    public class WalletDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public decimal Balance { get; set; }
        public decimal MonthlyBudget { get; set; }
        public string Currency { get; set; } = "MUR";
    }

    // TRANSACTIONS
    public class TransactionDto
    {
        public Guid Id { get; set; }
        public Guid WalletId { get; set; }
        public Guid CategoryId { get; set; }
        public string Type { get; set; } = null!;
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; } = "completed";
        public DateTime TransactionDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TransactionCategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
    }

    // LOANS
    public class LoanDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public decimal Amount { get; set; }
        public decimal? InterestRate { get; set; }
        public string Status { get; set; } = "submitted";
        public string? Name { get; set; }
        public string? Provider { get; set; }
        public decimal? RemainingBalance { get; set; }
        public decimal? MonthlyPayment { get; set; }
        public DateTime? NextPaymentDate { get; set; }
        public int Progress { get; set; }
    }

    public class LoanDocumentDto
    {
        public Guid Id { get; set; }
        public Guid LoanId { get; set; }
        public string FileUrl { get; set; } = null!;
        public string? DocumentType { get; set; }
    }

    public class LoanStatusHistoryDto
    {
        public Guid Id { get; set; }
        public Guid LoanId { get; set; }
        public string Status { get; set; } = null!;
        public DateTime ChangedAt { get; set; }
    }

    // INSURANCE
    public class InsuranceDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string PolicyNumber { get; set; } = null!;
        public decimal Premium { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal? Coverage { get; set; }
        public string? Type { get; set; }
        public string? Provider { get; set; }
        public string? Beneficiaries { get; set; }
    }

    public class InsurancePaymentDto
    {
        public Guid Id { get; set; }
        public Guid InsuranceId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }
    }

    public class InsuranceDocumentDto
    {
        public Guid Id { get; set; }
        public Guid InsuranceId { get; set; }
        public string FileUrl { get; set; } = null!;
        public string? DocumentType { get; set; }
    }

    // FINANCIAL PROFILE
    public class FinancialProfileDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public decimal? MonthlyIncome { get; set; }
        public decimal? MonthlyExpenses { get; set; }
        public string? EmploymentStatus { get; set; }
        public int? Dependents { get; set; }
        public string? RiskTolerance { get; set; }
        public decimal? SavingsGoal { get; set; }
        public DateTime? SavingsTargetDate { get; set; }
    }

    // AI PROFILE
    public class AiProfileDto
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public decimal? RiskScore { get; set; }
        public string? BehaviorClass { get; set; }
    }

    // RECOMMENDATIONS
    public class RecommendationDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? RecommendationType { get; set; }
    }

    public class RecommendationLogDto
    {
        public Guid Id { get; set; }
        public Guid RecommendationId { get; set; }
        public DateTime GeneratedAt { get; set; }
    }

    // LEARNING
    public class LearningModuleDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
    }

    public class LearningProgressDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid ModuleId { get; set; }
        public decimal Progress { get; set; }
        public bool Completed { get; set; }
    }

    // NOTIFICATIONS
    public class NotificationDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? Title { get; set; }
        public string? Message { get; set; }
        public string? NotificationType { get; set; }
        public bool IsRead { get; set; }
    }

    // REMINDERS
    public class ReminderDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? Message { get; set; }
        public DateTime? RemindAt { get; set; }
        public bool IsSent { get; set; }
    }

    // PAYMENTS
    public class PaymentTransactionDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public decimal Amount { get; set; }
        public string? TransactionType { get; set; }
        public string? Status { get; set; }
    }

    // EXTERNAL ACCOUNTS
    public class ExternalAccountDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? BankName { get; set; }
        public string? AccountNumber { get; set; }
        public string? AccountType { get; set; }
    }

    // CONSENTS
    public class ConsentDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? ConsentType { get; set; }
        public bool ConsentGiven { get; set; }
    }

    // AUDIT LOGS
    public class AuditLogDto
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public string Action { get; set; } = null!;
        public string? Entity { get; set; }
        public Guid? EntityId { get; set; }
    }

    // LOGIN ATTEMPTS
    public class LoginAttemptDto
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public bool Success { get; set; }
        public string? IpAddress { get; set; }
    }

    // SYSTEM SETTINGS
    public class SystemSettingDto
    {
        public Guid Id { get; set; }
        public string Key { get; set; } = null!;
        public string? Value { get; set; }
    }
}
