using InclusiveFinanceApp.Common.Models;
using InclusiveFinanceApp.Database;
using Microsoft.EntityFrameworkCore;

namespace InclusiveFinanceApp.Api.Services
{
    public class FinancialService : IFinancialService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<FinancialService> _logger;

        public FinancialService(AppDbContext context, ILogger<FinancialService> logger)
        {
            _context = context;
            _logger = logger;
        }
    }

    // ==================== ROLE SERVICE ====================
    public class RoleService : IRoleService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RoleService> _logger;

        public RoleService(AppDbContext context, ILogger<RoleService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Role>> GetAllRolesAsync()
        {
            try
            {
                return await _context.Roles.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving roles");
                throw;
            }
        }

        public async Task<Role?> GetRoleByIdAsync(Guid id)
        {
            try
            {
                return await _context.Roles.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving role {RoleId}", id);
                throw;
            }
        }

        public async Task<Role> CreateRoleAsync(Role role)
        {
            try
            {
                _context.Roles.Add(role);
                await _context.SaveChangesAsync();
                return role;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating role");
                throw;
            }
        }

        public async Task<bool> UpdateRoleAsync(Guid id, Role role)
        {
            try
            {
                var existing = await _context.Roles.FindAsync(id);
                if (existing == null) return false;

                existing.Name = role.Name;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating role {RoleId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteRoleAsync(Guid id)
        {
            try
            {
                var role = await _context.Roles.FindAsync(id);
                if (role == null) return false;

                _context.Roles.Remove(role);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting role {RoleId}", id);
                throw;
            }
        }
    }

    // ==================== USER ROLE SERVICE ====================
    public class UserRoleService : IUserRoleService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<UserRoleService> _logger;

        public UserRoleService(AppDbContext context, ILogger<UserRoleService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<UserRole>> GetAllUserRolesAsync()
        {
            try
            {
                return await _context.UserRoles.Include(ur => ur.User).Include(ur => ur.Role).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user roles");
                throw;
            }
        }

        public async Task<UserRole?> GetUserRoleByIdAsync(Guid id)
        {
            try
            {
                return await _context.UserRoles.Include(ur => ur.User).Include(ur => ur.Role).FirstOrDefaultAsync(ur => ur.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user role {UserRoleId}", id);
                throw;
            }
        }

        public async Task<List<UserRole>> GetUserRolesByUserIdAsync(Guid userId)
        {
            try
            {
                return await _context.UserRoles.Where(ur => ur.UserId == userId).Include(ur => ur.Role).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user roles for user {UserId}", userId);
                throw;
            }
        }

        public async Task<UserRole> CreateUserRoleAsync(UserRole userRole)
        {
            try
            {
                _context.UserRoles.Add(userRole);
                await _context.SaveChangesAsync();
                return userRole;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user role");
                throw;
            }
        }

        public async Task<bool> DeleteUserRoleAsync(Guid id)
        {
            try
            {
                var userRole = await _context.UserRoles.FindAsync(id);
                if (userRole == null) return false;

                _context.UserRoles.Remove(userRole);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user role {UserRoleId}", id);
                throw;
            }
        }
    }

    // ==================== WALLET SERVICE ====================
    public class WalletService : IWalletService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<WalletService> _logger;

        public WalletService(AppDbContext context, ILogger<WalletService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Wallet>> GetAllWalletsAsync()
        {
            try
            {
                return await _context.Wallets
                    .Include(w => w.User)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving wallets");
                throw;
            }
        }

        public async Task<Wallet?> GetWalletByIdAsync(Guid id)
        {
            try
            {
                return await _context.Wallets
                    .Include(w => w.User)
                    .FirstOrDefaultAsync(w => w.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving wallet {WalletId}", id);
                throw;
            }
        }

        public async Task<List<Wallet>> GetWalletsByUserIdAsync(Guid userId)
        {
            try
            {
                return await _context.Wallets
                    .Where(w => w.UserId == userId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving wallets for user {UserId}", userId);
                throw;
            }
        }

        public async Task<Wallet> CreateWalletAsync(Wallet wallet)
        {
            try
            {
                wallet.CreatedAt = DateTime.UtcNow;

                _context.Wallets.Add(wallet);
                await _context.SaveChangesAsync();

                return wallet;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating wallet");
                throw;
            }
        }

        public async Task<bool> UpdateWalletAsync(Guid id, Wallet wallet)
        {
            try
            {
                var existing = await _context.Wallets.FindAsync(id);

                if (existing == null)
                    return false;

                existing.Balance = wallet.Balance;
                existing.Currency = wallet.Currency;
                existing.MonthlyBudget = wallet.MonthlyBudget;   

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating wallet {WalletId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteWalletAsync(Guid id)
        {
            try
            {
                var wallet = await _context.Wallets.FindAsync(id);

                if (wallet == null)
                    return false;

                _context.Wallets.Remove(wallet);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting wallet {WalletId}", id);
                throw;
            }
        }
    }
    // ==================== TRANSACTION SERVICE ====================
    public class TransactionService : ITransactionService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TransactionService> _logger;

        public TransactionService(AppDbContext context, ILogger<TransactionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Transaction>> GetAllTransactionsAsync()
        {
            try
            {
                return await _context.Transactions.Include(t => t.Wallet).Include(t => t.Category).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transactions");
                throw;
            }
        }

        public async Task<Transaction?> GetTransactionByIdAsync(Guid id)
        {
            try
            {
                return await _context.Transactions.Include(t => t.Wallet).Include(t => t.Category).FirstOrDefaultAsync(t => t.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transaction {TransactionId}", id);
                throw;
            }
        }

        public async Task<List<Transaction>> GetTransactionsByWalletIdAsync(Guid walletId)
        {
            try
            {
                return await _context.Transactions.Where(t => t.WalletId == walletId).Include(t => t.Category).OrderByDescending(t => t.CreatedAt).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transactions for wallet {WalletId}", walletId);
                throw;
            }
        }

        public async Task<Transaction> CreateTransactionAsync(Transaction transaction)
        {
            try
            {
                _context.Transactions.Add(transaction);
                await _context.SaveChangesAsync();
                return transaction;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating transaction");
                throw;
            }
        }

        public async Task<bool> UpdateTransactionAsync(Guid id, Transaction transaction)
        {
            try
            {
                var existing = await _context.Transactions.FindAsync(id);
                if (existing == null) return false;

                existing.Type = transaction.Type;
                existing.Amount = transaction.Amount;
                existing.Description = transaction.Description;
                existing.CategoryId = transaction.CategoryId;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating transaction {TransactionId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteTransactionAsync(Guid id)
        {
            try
            {
                var transaction = await _context.Transactions.FindAsync(id);
                if (transaction == null) return false;

                _context.Transactions.Remove(transaction);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting transaction {TransactionId}", id);
                throw;
            }
        }
    }

    // ==================== TRANSACTION CATEGORY SERVICE ====================
    public class TransactionCategoryService : ITransactionCategoryService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TransactionCategoryService> _logger;

        public TransactionCategoryService(AppDbContext context, ILogger<TransactionCategoryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<TransactionCategory>> GetAllCategoriesAsync()
        {
            try
            {
                return await _context.TransactionCategories.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transaction categories");
                throw;
            }
        }

        public async Task<TransactionCategory?> GetCategoryByIdAsync(Guid id)
        {
            try
            {
                return await _context.TransactionCategories.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving category {CategoryId}", id);
                throw;
            }
        }

        public async Task<TransactionCategory> CreateCategoryAsync(TransactionCategory category)
        {
            try
            {
                _context.TransactionCategories.Add(category);
                await _context.SaveChangesAsync();
                return category;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category");
                throw;
            }
        }

        public async Task<bool> UpdateCategoryAsync(Guid id, TransactionCategory category)
        {
            try
            {
                var existing = await _context.TransactionCategories.FindAsync(id);
                if (existing == null) return false;

                existing.Name = category.Name;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category {CategoryId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteCategoryAsync(Guid id)
        {
            try
            {
                var category = await _context.TransactionCategories.FindAsync(id);
                if (category == null) return false;

                _context.TransactionCategories.Remove(category);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category {CategoryId}", id);
                throw;
            }
        }
    }

    // ==================== LOAN SERVICE ====================
    public class LoanService : ILoanService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LoanService> _logger;

        public LoanService(AppDbContext context, ILogger<LoanService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Loan>> GetAllLoansAsync()
        {
            try
            {
                return await _context.Loans.Include(l => l.User).Include(l => l.LoanDocuments).Include(l => l.StatusHistory).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loans");
                throw;
            }
        }

        public async Task<Loan?> GetLoanByIdAsync(Guid id)
        {
            try
            {
                return await _context.Loans.Include(l => l.User).Include(l => l.LoanDocuments).Include(l => l.StatusHistory).FirstOrDefaultAsync(l => l.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loan {LoanId}", id);
                throw;
            }
        }

        public async Task<List<Loan>> GetLoansByUserIdAsync(Guid userId)
        {
            try
            {
                return await _context.Loans.Where(l => l.UserId == userId).Include(l => l.LoanDocuments).Include(l => l.StatusHistory).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loans for user {UserId}", userId);
                throw;
            }
        }

        public async Task<Loan> CreateLoanAsync(Loan loan)
        {
            try
            {
                _context.Loans.Add(loan);
                await _context.SaveChangesAsync();
                return loan;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating loan");
                throw;
            }
        }

        public async Task<bool> UpdateLoanAsync(Guid id, Loan loan)
        {
            try
            {
                var existing = await _context.Loans.FindAsync(id);
                if (existing == null) return false;

                existing.Amount = loan.Amount;
                existing.InterestRate = loan.InterestRate;
                existing.Status = loan.Status;
                existing.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating loan {LoanId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteLoanAsync(Guid id)
        {
            try
            {
                var loan = await _context.Loans.FindAsync(id);
                if (loan == null) return false;

                _context.Loans.Remove(loan);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting loan {LoanId}", id);
                throw;
            }
        }
    }

    // ==================== LOAN DOCUMENT SERVICE ====================
    public class LoanDocumentService : ILoanDocumentService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LoanDocumentService> _logger;

        public LoanDocumentService(AppDbContext context, ILogger<LoanDocumentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<LoanDocument>> GetAllLoanDocumentsAsync()
        {
            try
            {
                return await _context.LoanDocuments.Include(d => d.Loan).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loan documents");
                throw;
            }
        }

        public async Task<LoanDocument?> GetLoanDocumentByIdAsync(Guid id)
        {
            try
            {
                return await _context.LoanDocuments.Include(d => d.Loan).FirstOrDefaultAsync(d => d.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loan document {DocumentId}", id);
                throw;
            }
        }

        public async Task<List<LoanDocument>> GetLoanDocumentsByLoanIdAsync(Guid loanId)
        {
            try
            {
                return await _context.LoanDocuments.Where(d => d.LoanId == loanId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loan documents for loan {LoanId}", loanId);
                throw;
            }
        }

        public async Task<LoanDocument> CreateLoanDocumentAsync(LoanDocument document)
        {
            try
            {
                _context.LoanDocuments.Add(document);
                await _context.SaveChangesAsync();
                return document;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating loan document");
                throw;
            }
        }

        public async Task<bool> UpdateLoanDocumentAsync(Guid id, LoanDocument document)
        {
            try
            {
                var existing = await _context.LoanDocuments.FindAsync(id);
                if (existing == null) return false;

                existing.FileUrl = document.FileUrl;
                existing.DocumentType = document.DocumentType;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating loan document {DocumentId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteLoanDocumentAsync(Guid id)
        {
            try
            {
                var document = await _context.LoanDocuments.FindAsync(id);
                if (document == null) return false;

                _context.LoanDocuments.Remove(document);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting loan document {DocumentId}", id);
                throw;
            }
        }
    }

    // ==================== LOAN STATUS HISTORY SERVICE ====================
    public class LoanStatusHistoryService : ILoanStatusHistoryService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LoanStatusHistoryService> _logger;

        public LoanStatusHistoryService(AppDbContext context, ILogger<LoanStatusHistoryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<LoanStatusHistory>> GetAllAsync()
        {
            try
            {
                return await _context.LoanStatusHistories.Include(h => h.Loan).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loan status histories");
                throw;
            }
        }

        public async Task<LoanStatusHistory?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.LoanStatusHistories.Include(h => h.Loan).FirstOrDefaultAsync(h => h.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loan status history {HistoryId}", id);
                throw;
            }
        }

        public async Task<List<LoanStatusHistory>> GetByLoanIdAsync(Guid loanId)
        {
            try
            {
                return await _context.LoanStatusHistories.Where(h => h.LoanId == loanId).OrderByDescending(h => h.ChangedAt).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving loan status histories for loan {LoanId}", loanId);
                throw;
            }
        }

        public async Task<LoanStatusHistory> CreateAsync(LoanStatusHistory history)
        {
            try
            {
                _context.LoanStatusHistories.Add(history);
                await _context.SaveChangesAsync();
                return history;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating loan status history");
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var history = await _context.LoanStatusHistories.FindAsync(id);
                if (history == null) return false;

                _context.LoanStatusHistories.Remove(history);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting loan status history {HistoryId}", id);
                throw;
            }
        }
    }

    // ==================== INSURANCE SERVICE ====================

    // ==================== INSURANCE SERVICE ====================
    public class InsuranceService : IInsuranceService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<InsuranceService> _logger;

        public InsuranceService(AppDbContext context, ILogger<InsuranceService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Insurance>> GetAllInsurancesAsync()
        {
            try
            {
                return await _context.Insurances
                    .Include(i => i.User)
                    .Include(i => i.InsuranceDocuments)
                    .Include(i => i.InsurancePayments)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurances");
                throw;
            }
        }

        public async Task<Insurance?> GetInsuranceByIdAsync(Guid id)
        {
            try
            {
                return await _context.Insurances
                    .Include(i => i.User)
                    .Include(i => i.InsuranceDocuments)
                    .Include(i => i.InsurancePayments)
                    .FirstOrDefaultAsync(i => i.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurance {InsuranceId}", id);
                throw;
            }
        }

        public async Task<List<Insurance>> GetInsurancesByUserIdAsync(Guid userId)
        {
            try
            {
                return await _context.Insurances
                    .Where(i => i.UserId == userId)
                    .Include(i => i.InsuranceDocuments)
                    .Include(i => i.InsurancePayments)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurances for user {UserId}", userId);
                throw;
            }
        }

        public async Task<Insurance> CreateInsuranceAsync(Insurance insurance)
        {
            try
            {
                _context.Insurances.Add(insurance);
                await _context.SaveChangesAsync();
                return insurance;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating insurance");
                throw;
            }
        }

        public async Task<bool> UpdateInsuranceAsync(Guid id, Insurance insurance)
        {
            try
            {
                var existing = await _context.Insurances.FindAsync(id);
                if (existing == null) return false;

                existing.PolicyNumber = insurance.PolicyNumber;
                existing.Premium = insurance.Premium;
                existing.Coverage = insurance.Coverage;
                existing.Type = insurance.Type;
                existing.Provider = insurance.Provider;
                existing.Beneficiaries = insurance.Beneficiaries;
                existing.StartDate = insurance.StartDate;
                existing.EndDate = insurance.EndDate;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating insurance {InsuranceId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteInsuranceAsync(Guid id)
        {
            try
            {
                var insurance = await _context.Insurances.FindAsync(id);
                if (insurance == null) return false;

                _context.Insurances.Remove(insurance);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting insurance {InsuranceId}", id);
                throw;
            }
        }
    }

    // ==================== INSURANCE DOCUMENT SERVICE ====================
    public class InsuranceDocumentService : IInsuranceDocumentService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<InsuranceDocumentService> _logger;

        public InsuranceDocumentService(AppDbContext context, ILogger<InsuranceDocumentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<InsuranceDocument>> GetAllAsync()
        {
            try
            {
                return await _context.InsuranceDocuments.Include(d => d.Insurance).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurance documents");
                throw;
            }
        }

        public async Task<InsuranceDocument?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.InsuranceDocuments.Include(d => d.Insurance).FirstOrDefaultAsync(d => d.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurance document {DocumentId}", id);
                throw;
            }
        }

        public async Task<List<InsuranceDocument>> GetByInsuranceIdAsync(Guid insuranceId)
        {
            try
            {
                return await _context.InsuranceDocuments.Where(d => d.InsuranceId == insuranceId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurance documents for insurance {InsuranceId}", insuranceId);
                throw;
            }
        }

        public async Task<InsuranceDocument> CreateAsync(InsuranceDocument document)
        {
            try
            {
                _context.InsuranceDocuments.Add(document);
                await _context.SaveChangesAsync();
                return document;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating insurance document");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Guid id, InsuranceDocument document)
        {
            try
            {
                var existing = await _context.InsuranceDocuments.FindAsync(id);
                if (existing == null) return false;

                existing.FileUrl = document.FileUrl;
                existing.DocumentType = document.DocumentType;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating insurance document {DocumentId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var document = await _context.InsuranceDocuments.FindAsync(id);
                if (document == null) return false;

                _context.InsuranceDocuments.Remove(document);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting insurance document {DocumentId}", id);
                throw;
            }
        }
    }

    // ==================== INSURANCE PAYMENT SERVICE ====================
    public class InsurancePaymentService : IInsurancePaymentService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<InsurancePaymentService> _logger;

        public InsurancePaymentService(AppDbContext context, ILogger<InsurancePaymentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<InsurancePayment>> GetAllAsync()
        {
            try
            {
                return await _context.InsurancePayments.Include(p => p.Insurance).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurance payments");
                throw;
            }
        }

        public async Task<InsurancePayment?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.InsurancePayments.Include(p => p.Insurance).FirstOrDefaultAsync(p => p.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurance payment {PaymentId}", id);
                throw;
            }
        }

        public async Task<List<InsurancePayment>> GetByInsuranceIdAsync(Guid insuranceId)
        {
            try
            {
                return await _context.InsurancePayments.Where(p => p.InsuranceId == insuranceId).OrderByDescending(p => p.PaidAt).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving insurance payments for insurance {InsuranceId}", insuranceId);
                throw;
            }
        }

        public async Task<InsurancePayment> CreateAsync(InsurancePayment payment)
        {
            try
            {
                _context.InsurancePayments.Add(payment);
                await _context.SaveChangesAsync();
                return payment;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating insurance payment");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Guid id, InsurancePayment payment)
        {
            try
            {
                var existing = await _context.InsurancePayments.FindAsync(id);
                if (existing == null) return false;

                existing.Amount = payment.Amount;
                existing.PaidAt = payment.PaidAt;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating insurance payment {PaymentId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var payment = await _context.InsurancePayments.FindAsync(id);
                if (payment == null) return false;

                _context.InsurancePayments.Remove(payment);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting insurance payment {PaymentId}", id);
                throw;
            }
        }
    }

    // ==================== AI PROFILE SERVICE ====================
    public class AiProfileService : IAiProfileService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AiProfileService> _logger;

        public AiProfileService(AppDbContext context, ILogger<AiProfileService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<AiProfile>> GetAllAsync()
        {
            try
            {
                return await _context.AiProfiles.Include(p => p.User).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving AI profiles");
                throw;
            }
        }

        public async Task<AiProfile?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.AiProfiles.Include(p => p.User).FirstOrDefaultAsync(p => p.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving AI profile {ProfileId}", id);
                throw;
            }
        }

        public async Task<AiProfile?> GetByUserIdAsync(Guid userId)
        {
            try
            {
                return await _context.AiProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving AI profile for user {UserId}", userId);
                throw;
            }
        }

        public async Task<AiProfile> CreateAsync(AiProfile profile)
        {
            try
            {
                _context.AiProfiles.Add(profile);
                await _context.SaveChangesAsync();
                return profile;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating AI profile");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Guid id, AiProfile profile)
        {
            try
            {
                var existing = await _context.AiProfiles.FindAsync(id);
                if (existing == null) return false;

                existing.RiskScore = profile.RiskScore;
                existing.BehaviorClass = profile.BehaviorClass;
                existing.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating AI profile {ProfileId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var profile = await _context.AiProfiles.FindAsync(id);
                if (profile == null) return false;

                _context.AiProfiles.Remove(profile);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting AI profile {ProfileId}", id);
                throw;
            }
        }
    }

    // ==================== RECOMMENDATION SERVICE ====================
    public class RecommendationService : IRecommendationService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RecommendationService> _logger;

        public RecommendationService(AppDbContext context, ILogger<RecommendationService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Recommendation>> GetAllAsync()
        {
            try
            {
                return await _context.Recommendations.Include(r => r.User).Include(r => r.RecommendationLogs).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recommendations");
                throw;
            }
        }

        public async Task<Recommendation?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.Recommendations.Include(r => r.User).Include(r => r.RecommendationLogs).FirstOrDefaultAsync(r => r.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recommendation {RecommendationId}", id);
                throw;
            }
        }

        public async Task<List<Recommendation>> GetByUserIdAsync(Guid userId)
        {
            try
            {
                return await _context.Recommendations.Where(r => r.UserId == userId).Include(r => r.RecommendationLogs).OrderByDescending(r => r.CreatedAt).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recommendations for user {UserId}", userId);
                throw;
            }
        }

        public async Task<Recommendation> CreateAsync(Recommendation recommendation)
        {
            try
            {
                _context.Recommendations.Add(recommendation);
                await _context.SaveChangesAsync();
                return recommendation;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating recommendation");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Guid id, Recommendation recommendation)
        {
            try
            {
                var existing = await _context.Recommendations.FindAsync(id);
                if (existing == null) return false;

                existing.Title = recommendation.Title;
                existing.Description = recommendation.Description;
                existing.RecommendationType = recommendation.RecommendationType;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating recommendation {RecommendationId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var recommendation = await _context.Recommendations.FindAsync(id);
                if (recommendation == null) return false;

                _context.Recommendations.Remove(recommendation);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting recommendation {RecommendationId}", id);
                throw;
            }
        }
    }

    // ==================== RECOMMENDATION LOG SERVICE ====================
    public class RecommendationLogService : IRecommendationLogService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RecommendationLogService> _logger;

        public RecommendationLogService(AppDbContext context, ILogger<RecommendationLogService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<RecommendationLog>> GetAllAsync()
        {
            try
            {
                return await _context.RecommendationLogs.Include(l => l.Recommendation).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recommendation logs");
                throw;
            }
        }

        public async Task<RecommendationLog?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.RecommendationLogs.Include(l => l.Recommendation).FirstOrDefaultAsync(l => l.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recommendation log {LogId}", id);
                throw;
            }
        }

        public async Task<List<RecommendationLog>> GetByRecommendationIdAsync(Guid recommendationId)
        {
            try
            {
                return await _context.RecommendationLogs.Where(l => l.RecommendationId == recommendationId).OrderByDescending(l => l.GeneratedAt).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving logs for recommendation {RecommendationId}", recommendationId);
                throw;
            }
        }

        public async Task<RecommendationLog> CreateAsync(RecommendationLog log)
        {
            try
            {
                _context.RecommendationLogs.Add(log);
                await _context.SaveChangesAsync();
                return log;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating recommendation log");
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var log = await _context.RecommendationLogs.FindAsync(id);
                if (log == null) return false;

                _context.RecommendationLogs.Remove(log);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting recommendation log {LogId}", id);
                throw;
            }
        }
    }

    // ==================== LEARNING MODULE SERVICE ====================
    public class LearningModuleService : ILearningModuleService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LearningModuleService> _logger;

        public LearningModuleService(AppDbContext context, ILogger<LearningModuleService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<LearningModule>> GetAllAsync()
        {
            try
            {
                return await _context.LearningModules.Include(m => m.LearningProgresses).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving learning modules");
                throw;
            }
        }

        public async Task<LearningModule?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.LearningModules.Include(m => m.LearningProgresses).FirstOrDefaultAsync(m => m.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving learning module {ModuleId}", id);
                throw;
            }
        }

        public async Task<LearningModule> CreateAsync(LearningModule module)
        {
            try
            {
                _context.LearningModules.Add(module);
                await _context.SaveChangesAsync();
                return module;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating learning module");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Guid id, LearningModule module)
        {
            try
            {
                var existing = await _context.LearningModules.FindAsync(id);
                if (existing == null) return false;

                existing.Title = module.Title;
                existing.Description = module.Description;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating learning module {ModuleId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var module = await _context.LearningModules.FindAsync(id);
                if (module == null) return false;

                _context.LearningModules.Remove(module);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting learning module {ModuleId}", id);
                throw;
            }
        }
    }

    // ==================== LEARNING PROGRESS SERVICE ====================
    public class LearningProgressService : ILearningProgressService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LearningProgressService> _logger;

        public LearningProgressService(AppDbContext context, ILogger<LearningProgressService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<LearningProgress>> GetAllAsync()
        {
            try
            {
                return await _context.LearningProgresses.Include(p => p.User).Include(p => p.Module).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving learning progresses");
                throw;
            }
        }

        public async Task<LearningProgress?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.LearningProgresses.Include(p => p.User).Include(p => p.Module).FirstOrDefaultAsync(p => p.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving learning progress {ProgressId}", id);
                throw;
            }
        }

        public async Task<List<LearningProgress>> GetByUserIdAsync(Guid userId)
        {
            try
            {
                return await _context.LearningProgresses.Where(p => p.UserId == userId).Include(p => p.Module).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving learning progresses for user {UserId}", userId);
                throw;
            }
        }

        public async Task<List<LearningProgress>> GetByModuleIdAsync(Guid moduleId)
        {
            try
            {
                return await _context.LearningProgresses.Where(p => p.ModuleId == moduleId).Include(p => p.User).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving learning progresses for module {ModuleId}", moduleId);
                throw;
            }
        }

        public async Task<LearningProgress> CreateAsync(LearningProgress progress)
        {
            try
            {
                _context.LearningProgresses.Add(progress);
                await _context.SaveChangesAsync();
                return progress;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating learning progress");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Guid id, LearningProgress progress)
        {
            try
            {
                var existing = await _context.LearningProgresses.FindAsync(id);
                if (existing == null) return false;

                existing.Progress = progress.Progress;
                existing.Completed = progress.Completed;
                existing.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating learning progress {ProgressId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var progress = await _context.LearningProgresses.FindAsync(id);
                if (progress == null) return false;

                _context.LearningProgresses.Remove(progress);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting learning progress {ProgressId}", id);
                throw;
            }
        }
    }

    // ==================== NOTIFICATION SERVICE ====================
    public class NotificationService : INotificationService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(AppDbContext context, ILogger<NotificationService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Notification>> GetAllAsync()
        {
            try
            {
                return await _context.Notifications.Include(n => n.User).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving notifications");
                throw;
            }
        }

        public async Task<Notification?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.Notifications.Include(n => n.User).FirstOrDefaultAsync(n => n.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving notification {NotificationId}", id);
                throw;
            }
        }

        public async Task<List<Notification>> GetByUserIdAsync(Guid userId)
        {
            try
            {
                return await _context.Notifications.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving notifications for user {UserId}", userId);
                throw;
            }
        }

        public async Task<Notification> CreateAsync(Notification notification)
        {
            try
            {
                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();
                return notification;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating notification");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Guid id, Notification notification)
        {
            try
            {
                var existing = await _context.Notifications.FindAsync(id);
                if (existing == null) return false;

                existing.Title = notification.Title;
                existing.Message = notification.Message;
                existing.NotificationType = notification.NotificationType;
                existing.IsRead = notification.IsRead;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating notification {NotificationId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var notification = await _context.Notifications.FindAsync(id);
                if (notification == null) return false;

                _context.Notifications.Remove(notification);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting notification {NotificationId}", id);
                throw;
            }
        }
    }

    // ==================== REMINDER SERVICE ====================
    public class ReminderService : IReminderService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ReminderService> _logger;

        public ReminderService(AppDbContext context, ILogger<ReminderService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Reminder>> GetAllAsync()
        {
            try
            {
                return await _context.Reminders.Include(r => r.User).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving reminders");
                throw;
            }
        }

        public async Task<Reminder?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.Reminders.Include(r => r.User).FirstOrDefaultAsync(r => r.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving reminder {ReminderId}", id);
                throw;
            }
        }

        public async Task<List<Reminder>> GetByUserIdAsync(Guid userId)
        {
            try
            {
                return await _context.Reminders.Where(r => r.UserId == userId).OrderBy(r => r.RemindAt).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving reminders for user {UserId}", userId);
                throw;
            }
        }

        public async Task<Reminder> CreateAsync(Reminder reminder)
        {
            try
            {
                _context.Reminders.Add(reminder);
                await _context.SaveChangesAsync();
                return reminder;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating reminder");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Guid id, Reminder reminder)
        {
            try
            {
                var existing = await _context.Reminders.FindAsync(id);
                if (existing == null) return false;

                existing.Message = reminder.Message;
                existing.RemindAt = reminder.RemindAt;
                existing.IsSent = reminder.IsSent;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating reminder {ReminderId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var reminder = await _context.Reminders.FindAsync(id);
                if (reminder == null) return false;

                _context.Reminders.Remove(reminder);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting reminder {ReminderId}", id);
                throw;
            }
        }
    }

    // ==================== AUDIT LOG SERVICE ====================
    public class AuditLogService : IAuditLogService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AuditLogService> _logger;

        public AuditLogService(AppDbContext context, ILogger<AuditLogService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<AuditLog>> GetAllAsync()
        {
            try
            {
                return await _context.AuditLogs.Include(l => l.User).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving audit logs");
                throw;
            }
        }

        public async Task<AuditLog?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.AuditLogs.Include(l => l.User).FirstOrDefaultAsync(l => l.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving audit log {LogId}", id);
                throw;
            }
        }

        public async Task<List<AuditLog>> GetByUserIdAsync(Guid userId)
        {
            try
            {
                return await _context.AuditLogs.Where(l => l.UserId == userId).OrderByDescending(l => l.CreatedAt).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving audit logs for user {UserId}", userId);
                throw;
            }
        }

        public async Task<AuditLog> CreateAsync(AuditLog log)
        {
            try
            {
                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync();
                return log;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating audit log");
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var log = await _context.AuditLogs.FindAsync(id);
                if (log == null) return false;

                _context.AuditLogs.Remove(log);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting audit log {LogId}", id);
                throw;
            }
        }
    }

    // ==================== LOGIN ATTEMPT SERVICE ====================
    public class LoginAttemptService : ILoginAttemptService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LoginAttemptService> _logger;

        public LoginAttemptService(AppDbContext context, ILogger<LoginAttemptService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<LoginAttempt>> GetAllAsync()
        {
            try
            {
                return await _context.LoginAttempts.Include(a => a.User).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving login attempts");
                throw;
            }
        }

        public async Task<LoginAttempt?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.LoginAttempts.Include(a => a.User).FirstOrDefaultAsync(a => a.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving login attempt {AttemptId}", id);
                throw;
            }
        }

        public async Task<List<LoginAttempt>> GetByUserIdAsync(Guid userId)
        {
            try
            {
                return await _context.LoginAttempts.Where(a => a.UserId == userId).OrderByDescending(a => a.AttemptedAt).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving login attempts for user {UserId}", userId);
                throw;
            }
        }

        public async Task<LoginAttempt> CreateAsync(LoginAttempt attempt)
        {
            try
            {
                _context.LoginAttempts.Add(attempt);
                await _context.SaveChangesAsync();
                return attempt;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating login attempt");
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var attempt = await _context.LoginAttempts.FindAsync(id);
                if (attempt == null) return false;

                _context.LoginAttempts.Remove(attempt);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting login attempt {AttemptId}", id);
                throw;
            }
        }
    }

    // ==================== CONSENT SERVICE ====================
    public class ConsentService : IConsentService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ConsentService> _logger;

        public ConsentService(AppDbContext context, ILogger<ConsentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Consent>> GetAllAsync()
        {
            try
            {
                return await _context.Consents.Include(c => c.User).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving consents");
                throw;
            }
        }

        public async Task<Consent?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.Consents.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving consent {ConsentId}", id);
                throw;
            }
        }

        public async Task<List<Consent>> GetByUserIdAsync(Guid userId)
        {
            try
            {
                return await _context.Consents.Where(c => c.UserId == userId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving consents for user {UserId}", userId);
                throw;
            }
        }

        public async Task<Consent> CreateAsync(Consent consent)
        {
            try
            {
                _context.Consents.Add(consent);
                await _context.SaveChangesAsync();
                return consent;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating consent");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Guid id, Consent consent)
        {
            try
            {
                var existing = await _context.Consents.FindAsync(id);
                if (existing == null) return false;

                existing.ConsentType = consent.ConsentType;
                existing.ConsentGiven = consent.ConsentGiven;
                existing.GivenAt = consent.GivenAt;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating consent {ConsentId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var consent = await _context.Consents.FindAsync(id);
                if (consent == null) return false;

                _context.Consents.Remove(consent);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting consent {ConsentId}", id);
                throw;
            }
        }
    }

    // ==================== EXTERNAL ACCOUNT SERVICE ====================
    public class ExternalAccountService : IExternalAccountService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ExternalAccountService> _logger;

        public ExternalAccountService(AppDbContext context, ILogger<ExternalAccountService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<ExternalAccount>> GetAllAsync()
        {
            try
            {
                return await _context.ExternalAccounts.Include(a => a.User).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving external accounts");
                throw;
            }
        }

        public async Task<ExternalAccount?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.ExternalAccounts.Include(a => a.User).FirstOrDefaultAsync(a => a.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving external account {AccountId}", id);
                throw;
            }
        }

        public async Task<List<ExternalAccount>> GetByUserIdAsync(Guid userId)
        {
            try
            {
                return await _context.ExternalAccounts.Where(a => a.UserId == userId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving external accounts for user {UserId}", userId);
                throw;
            }
        }

        public async Task<ExternalAccount> CreateAsync(ExternalAccount account)
        {
            try
            {
                _context.ExternalAccounts.Add(account);
                await _context.SaveChangesAsync();
                return account;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating external account");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Guid id, ExternalAccount account)
        {
            try
            {
                var existing = await _context.ExternalAccounts.FindAsync(id);
                if (existing == null) return false;

                existing.BankName = account.BankName;
                existing.AccountNumber = account.AccountNumber;
                existing.AccountType = account.AccountType;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating external account {AccountId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var account = await _context.ExternalAccounts.FindAsync(id);
                if (account == null) return false;

                _context.ExternalAccounts.Remove(account);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting external account {AccountId}", id);
                throw;
            }
        }
    }

    // ==================== PAYMENT TRANSACTION SERVICE ====================
    public class PaymentTransactionService : IPaymentTransactionService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<PaymentTransactionService> _logger;

        public PaymentTransactionService(AppDbContext context, ILogger<PaymentTransactionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<PaymentTransaction>> GetAllAsync()
        {
            try
            {
                return await _context.PaymentTransactions.Include(t => t.User).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment transactions");
                throw;
            }
        }

        public async Task<PaymentTransaction?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.PaymentTransactions.Include(t => t.User).FirstOrDefaultAsync(t => t.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment transaction {TransactionId}", id);
                throw;
            }
        }

        public async Task<List<PaymentTransaction>> GetByUserIdAsync(Guid userId)
        {
            try
            {
                return await _context.PaymentTransactions.Where(t => t.UserId == userId).OrderByDescending(t => t.CreatedAt).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment transactions for user {UserId}", userId);
                throw;
            }
        }

        public async Task<PaymentTransaction> CreateAsync(PaymentTransaction transaction)
        {
            try
            {
                _context.PaymentTransactions.Add(transaction);
                await _context.SaveChangesAsync();
                return transaction;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment transaction");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Guid id, PaymentTransaction transaction)
        {
            try
            {
                var existing = await _context.PaymentTransactions.FindAsync(id);
                if (existing == null) return false;

                existing.Amount = transaction.Amount;
                existing.TransactionType = transaction.TransactionType;
                existing.Status = transaction.Status;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating payment transaction {TransactionId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var transaction = await _context.PaymentTransactions.FindAsync(id);
                if (transaction == null) return false;

                _context.PaymentTransactions.Remove(transaction);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting payment transaction {TransactionId}", id);
                throw;
            }
        }
    }

    // ==================== SYSTEM SETTING SERVICE ====================
    public class SystemSettingService : ISystemSettingService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<SystemSettingService> _logger;

        public SystemSettingService(AppDbContext context, ILogger<SystemSettingService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<SystemSetting>> GetAllAsync()
        {
            try
            {
                return await _context.SystemSettings.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving system settings");
                throw;
            }
        }

        public async Task<SystemSetting?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.SystemSettings.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving system setting {SettingId}", id);
                throw;
            }
        }

        public async Task<SystemSetting?> GetByKeyAsync(string key)
        {
            try
            {
                return await _context.SystemSettings.FirstOrDefaultAsync(s => s.Key == key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving system setting with key {Key}", key);
                throw;
            }
        }

        public async Task<SystemSetting> CreateAsync(SystemSetting setting)
        {
            try
            {
                _context.SystemSettings.Add(setting);
                await _context.SaveChangesAsync();
                return setting;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating system setting");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Guid id, SystemSetting setting)
        {
            try
            {
                var existing = await _context.SystemSettings.FindAsync(id);
                if (existing == null) return false;

                existing.Key = setting.Key;
                existing.Value = setting.Value;
                existing.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating system setting {SettingId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var setting = await _context.SystemSettings.FindAsync(id);
                if (setting == null) return false;

                _context.SystemSettings.Remove(setting);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting system setting {SettingId}", id);
                throw;
            }
        }
    }
}
