using InclusiveFinanceApp.Common.Models;

namespace InclusiveFinanceApp.Api.Services
{
    public interface IFinancialService
    {
    }

    // ==================== ROLES ====================
    public interface IRoleService
    {
        Task<List<Role>> GetAllRolesAsync();
        Task<Role?> GetRoleByIdAsync(Guid id);
        Task<Role> CreateRoleAsync(Role role);
        Task<bool> UpdateRoleAsync(Guid id, Role role);
        Task<bool> DeleteRoleAsync(Guid id);
    }

    // ==================== USER ROLES ====================
    public interface IUserRoleService
    {
        Task<List<UserRole>> GetAllUserRolesAsync();
        Task<UserRole?> GetUserRoleByIdAsync(Guid id);
        Task<List<UserRole>> GetUserRolesByUserIdAsync(Guid userId);
        Task<UserRole> CreateUserRoleAsync(UserRole userRole);
        Task<bool> DeleteUserRoleAsync(Guid id);
    }

    // ==================== WALLETS ====================
    public interface IWalletService
    {
        Task<List<Wallet>> GetAllWalletsAsync();
        Task<Wallet?> GetWalletByIdAsync(Guid id);
        Task<List<Wallet>> GetWalletsByUserIdAsync(Guid userId);
        Task<Wallet> CreateWalletAsync(Wallet wallet);
        Task<bool> UpdateWalletAsync(Guid id, Wallet wallet);
        Task<bool> DeleteWalletAsync(Guid id);
    }

    // ==================== TRANSACTIONS ====================
    public interface ITransactionService
    {
        Task<List<Transaction>> GetAllTransactionsAsync();
        Task<Transaction?> GetTransactionByIdAsync(Guid id);
        Task<List<Transaction>> GetTransactionsByWalletIdAsync(Guid walletId);
        Task<Transaction> CreateTransactionAsync(Transaction transaction);
        Task<bool> UpdateTransactionAsync(Guid id, Transaction transaction);
        Task<bool> DeleteTransactionAsync(Guid id);
    }

    // ==================== TRANSACTION CATEGORIES ====================
    public interface ITransactionCategoryService
    {
        Task<List<TransactionCategory>> GetAllCategoriesAsync();
        Task<TransactionCategory?> GetCategoryByIdAsync(Guid id);
        Task<TransactionCategory> CreateCategoryAsync(TransactionCategory category);
        Task<bool> UpdateCategoryAsync(Guid id, TransactionCategory category);
        Task<bool> DeleteCategoryAsync(Guid id);
    }

    // ==================== LOANS ====================
    public interface ILoanService
    {
        Task<List<Loan>> GetAllLoansAsync();
        Task<Loan?> GetLoanByIdAsync(Guid id);
        Task<List<Loan>> GetLoansByUserIdAsync(Guid userId);
        Task<Loan> CreateLoanAsync(Loan loan);
        Task<bool> UpdateLoanAsync(Guid id, Loan loan);
        Task<bool> DeleteLoanAsync(Guid id);
    }

    // ==================== LOAN DOCUMENTS ====================
    public interface ILoanDocumentService
    {
        Task<List<LoanDocument>> GetAllLoanDocumentsAsync();
        Task<LoanDocument?> GetLoanDocumentByIdAsync(Guid id);
        Task<List<LoanDocument>> GetLoanDocumentsByLoanIdAsync(Guid loanId);
        Task<LoanDocument> CreateLoanDocumentAsync(LoanDocument document);
        Task<bool> UpdateLoanDocumentAsync(Guid id, LoanDocument document);
        Task<bool> DeleteLoanDocumentAsync(Guid id);
    }

    // ==================== LOAN STATUS HISTORY ====================
    public interface ILoanStatusHistoryService
    {
        Task<List<LoanStatusHistory>> GetAllAsync();
        Task<LoanStatusHistory?> GetByIdAsync(Guid id);
        Task<List<LoanStatusHistory>> GetByLoanIdAsync(Guid loanId);
        Task<LoanStatusHistory> CreateAsync(LoanStatusHistory history);
        Task<bool> DeleteAsync(Guid id);
    }

    // ==================== INSURANCES ====================
    public interface IInsuranceService
    {
        Task<List<Insurance>> GetAllInsurancesAsync();
        Task<Insurance?> GetInsuranceByIdAsync(Guid id);
        Task<List<Insurance>> GetInsurancesByUserIdAsync(Guid userId);
        Task<Insurance> CreateInsuranceAsync(Insurance insurance);
        Task<bool> UpdateInsuranceAsync(Guid id, Insurance insurance);
        Task<bool> DeleteInsuranceAsync(Guid id);
    }

    // ==================== INSURANCE DOCUMENTS ====================
    public interface IInsuranceDocumentService
    {
        Task<List<InsuranceDocument>> GetAllAsync();
        Task<InsuranceDocument?> GetByIdAsync(Guid id);
        Task<List<InsuranceDocument>> GetByInsuranceIdAsync(Guid insuranceId);
        Task<InsuranceDocument> CreateAsync(InsuranceDocument document);
        Task<bool> UpdateAsync(Guid id, InsuranceDocument document);
        Task<bool> DeleteAsync(Guid id);
    }

    // ==================== INSURANCE PAYMENTS ====================
    public interface IInsurancePaymentService
    {
        Task<List<InsurancePayment>> GetAllAsync();
        Task<InsurancePayment?> GetByIdAsync(Guid id);
        Task<List<InsurancePayment>> GetByInsuranceIdAsync(Guid insuranceId);
        Task<InsurancePayment> CreateAsync(InsurancePayment payment);
        Task<bool> UpdateAsync(Guid id, InsurancePayment payment);
        Task<bool> DeleteAsync(Guid id);
    }

    // ==================== AI PROFILES ====================
    public interface IAiProfileService
    {
        Task<List<AiProfile>> GetAllAsync();
        Task<AiProfile?> GetByIdAsync(Guid id);
        Task<AiProfile?> GetByUserIdAsync(Guid userId);
        Task<AiProfile> CreateAsync(AiProfile profile);
        Task<bool> UpdateAsync(Guid id, AiProfile profile);
        Task<bool> DeleteAsync(Guid id);
    }

    // ==================== RECOMMENDATIONS ====================
    public interface IRecommendationService
    {
        Task<List<Recommendation>> GetAllAsync();
        Task<Recommendation?> GetByIdAsync(Guid id);
        Task<List<Recommendation>> GetByUserIdAsync(Guid userId);
        Task<Recommendation> CreateAsync(Recommendation recommendation);
        Task<bool> UpdateAsync(Guid id, Recommendation recommendation);
        Task<bool> DeleteAsync(Guid id);
    }

    // ==================== RECOMMENDATION LOGS ====================
    public interface IRecommendationLogService
    {
        Task<List<RecommendationLog>> GetAllAsync();
        Task<RecommendationLog?> GetByIdAsync(Guid id);
        Task<List<RecommendationLog>> GetByRecommendationIdAsync(Guid recommendationId);
        Task<RecommendationLog> CreateAsync(RecommendationLog log);
        Task<bool> DeleteAsync(Guid id);
    }

    // ==================== LEARNING MODULES ====================
    public interface ILearningModuleService
    {
        Task<List<LearningModule>> GetAllAsync();
        Task<LearningModule?> GetByIdAsync(Guid id);
        Task<LearningModule> CreateAsync(LearningModule module);
        Task<bool> UpdateAsync(Guid id, LearningModule module);
        Task<bool> DeleteAsync(Guid id);
    }

    // ==================== LEARNING PROGRESS ====================
    public interface ILearningProgressService
    {
        Task<List<LearningProgress>> GetAllAsync();
        Task<LearningProgress?> GetByIdAsync(Guid id);
        Task<List<LearningProgress>> GetByUserIdAsync(Guid userId);
        Task<List<LearningProgress>> GetByModuleIdAsync(Guid moduleId);
        Task<LearningProgress> CreateAsync(LearningProgress progress);
        Task<bool> UpdateAsync(Guid id, LearningProgress progress);
        Task<bool> DeleteAsync(Guid id);
    }

    // ==================== NOTIFICATIONS ====================
    public interface INotificationService
    {
        Task<List<Notification>> GetAllAsync();
        Task<Notification?> GetByIdAsync(Guid id);
        Task<List<Notification>> GetByUserIdAsync(Guid userId);
        Task<Notification> CreateAsync(Notification notification);
        Task<bool> UpdateAsync(Guid id, Notification notification);
        Task<bool> DeleteAsync(Guid id);
    }

    // ==================== REMINDERS ====================
    public interface IReminderService
    {
        Task<List<Reminder>> GetAllAsync();
        Task<Reminder?> GetByIdAsync(Guid id);
        Task<List<Reminder>> GetByUserIdAsync(Guid userId);
        Task<Reminder> CreateAsync(Reminder reminder);
        Task<bool> UpdateAsync(Guid id, Reminder reminder);
        Task<bool> DeleteAsync(Guid id);
    }

    // ==================== AUDIT LOGS ====================
    public interface IAuditLogService
    {
        Task<List<AuditLog>> GetAllAsync();
        Task<AuditLog?> GetByIdAsync(Guid id);
        Task<List<AuditLog>> GetByUserIdAsync(Guid userId);
        Task<AuditLog> CreateAsync(AuditLog log);
        Task<bool> DeleteAsync(Guid id);
    }

    // ==================== LOGIN ATTEMPTS ====================
    public interface ILoginAttemptService
    {
        Task<List<LoginAttempt>> GetAllAsync();
        Task<LoginAttempt?> GetByIdAsync(Guid id);
        Task<List<LoginAttempt>> GetByUserIdAsync(Guid userId);
        Task<LoginAttempt> CreateAsync(LoginAttempt attempt);
        Task<bool> DeleteAsync(Guid id);
    }

    // ==================== CONSENTS ====================
    public interface IConsentService
    {
        Task<List<Consent>> GetAllAsync();
        Task<Consent?> GetByIdAsync(Guid id);
        Task<List<Consent>> GetByUserIdAsync(Guid userId);
        Task<Consent> CreateAsync(Consent consent);
        Task<bool> UpdateAsync(Guid id, Consent consent);
        Task<bool> DeleteAsync(Guid id);
    }

    // ==================== EXTERNAL ACCOUNTS ====================
    public interface IExternalAccountService
    {
        Task<List<ExternalAccount>> GetAllAsync();
        Task<ExternalAccount?> GetByIdAsync(Guid id);
        Task<List<ExternalAccount>> GetByUserIdAsync(Guid userId);
        Task<ExternalAccount> CreateAsync(ExternalAccount account);
        Task<bool> UpdateAsync(Guid id, ExternalAccount account);
        Task<bool> DeleteAsync(Guid id);
    }

    // ==================== PAYMENT TRANSACTIONS ====================
    public interface IPaymentTransactionService
    {
        Task<List<PaymentTransaction>> GetAllAsync();
        Task<PaymentTransaction?> GetByIdAsync(Guid id);
        Task<List<PaymentTransaction>> GetByUserIdAsync(Guid userId);
        Task<PaymentTransaction> CreateAsync(PaymentTransaction transaction);
        Task<bool> UpdateAsync(Guid id, PaymentTransaction transaction);
        Task<bool> DeleteAsync(Guid id);
    }

    // ==================== SYSTEM SETTINGS ====================
    public interface ISystemSettingService
    {
        Task<List<SystemSetting>> GetAllAsync();
        Task<SystemSetting?> GetByIdAsync(Guid id);
        Task<SystemSetting?> GetByKeyAsync(string key);
        Task<SystemSetting> CreateAsync(SystemSetting setting);
        Task<bool> UpdateAsync(Guid id, SystemSetting setting);
        Task<bool> DeleteAsync(Guid id);
    }
}
