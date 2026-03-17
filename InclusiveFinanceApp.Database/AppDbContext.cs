using Microsoft.EntityFrameworkCore;
using InclusiveFinanceApp.Common.Models;

namespace InclusiveFinanceApp.Database
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        // Users & Roles
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }

        // Wallets & Transactions
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<TransactionCategory> TransactionCategories { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        public DbSet<FinancialProfile> FinancialProfiles { get; set; }


        // Loans
        public DbSet<Loan> Loans { get; set; }
        public DbSet<LoanDocument> LoanDocuments { get; set; }
        public DbSet<LoanStatusHistory> LoanStatusHistories { get; set; }

        // Insurance
        public DbSet<Insurance> Insurances { get; set; }
        public DbSet<InsuranceDocument> InsuranceDocuments { get; set; }
        public DbSet<InsurancePayment> InsurancePayments { get; set; }

        // AI & Recommendations
        public DbSet<AiProfile> AiProfiles { get; set; }
        public DbSet<Recommendation> Recommendations { get; set; }
        public DbSet<RecommendationLog> RecommendationLogs { get; set; }

        // Learning
        public DbSet<LearningModule> LearningModules { get; set; }
        public DbSet<LearningProgress> LearningProgresses { get; set; }

        // Notifications & Reminders
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Reminder> Reminders { get; set; }

        // Audit & Security
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<LoginAttempt> LoginAttempts { get; set; }
        public DbSet<Consent> Consents { get; set; }

        // Integrations
        public DbSet<ExternalAccount> ExternalAccounts { get; set; }
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
        public DbSet<SystemSetting> SystemSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==================== USERS & ROLES ====================
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .HasDefaultValueSql("uuid_generate_v4()");
                    
                entity.Property(e => e.Email)
                    .HasColumnName("email")
                    .IsRequired();
                    
                entity.Property(e => e.PasswordHash)
                    .HasColumnName("password_hash")
                    .IsRequired();
                    
                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("now()")
                    .HasColumnType("timestamp without time zone");
                    
                entity.Property(e => e.LastLogin)
                    .HasColumnName("last_login")
                    .HasDefaultValueSql("now()")
                    .HasColumnType("timestamp without time zone");
                    
                entity.HasIndex(e => e.Email).IsUnique();
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("roles");
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .HasDefaultValueSql("uuid_generate_v4()");
                    
                entity.Property(e => e.Name)
                    .HasColumnName("name")
                    .IsRequired();
                    
                entity.HasIndex(e => e.Name).IsUnique();
            });

            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.ToTable("user_roles");
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .HasDefaultValueSql("uuid_generate_v4()");
                    
                entity.Property(e => e.UserId)
                    .HasColumnName("user_id");
                    
                entity.Property(e => e.RoleId)
                    .HasColumnName("role_id");
                    
                entity.Property(e => e.AssignedAt)
                    .HasColumnName("assigned_at")
                    .HasColumnType("timestamp without time zone");
                    
                entity.HasOne(e => e.User)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                    
                entity.HasOne(e => e.Role)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(e => e.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);
                    
                entity.HasIndex(e => new { e.UserId, e.RoleId }).IsUnique();
            });

            // ==================== FINANCIAL PROFILE ====================
            modelBuilder.Entity<FinancialProfile>(entity =>
            {
                entity.ToTable("financial_profiles");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.UserId).HasColumnName("user_id").IsRequired();
                entity.Property(e => e.MonthlyIncome).HasColumnName("monthly_income").HasColumnType("numeric");
                entity.Property(e => e.MonthlyExpenses).HasColumnName("monthly_expenses").HasColumnType("numeric");
                entity.Property(e => e.EmploymentStatus).HasColumnName("employment_status");
                entity.Property(e => e.Dependents).HasColumnName("dependents");
                entity.Property(e => e.RiskTolerance).HasColumnName("risk_tolerance");
                entity.Property(e => e.SavingsGoal).HasColumnName("savings_goal").HasColumnType("numeric");
                entity.Property(e => e.SavingsTargetDate).HasColumnName("savings_target_date");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            });

            // ==================== WALLETS & TRANSACTIONS ====================
            modelBuilder.Entity<Wallet>(entity =>
            {
                entity.ToTable("wallets");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.Balance).HasColumnName("balance").HasColumnType("numeric").HasDefaultValue(0);
                entity.Property(e => e.Currency).HasColumnName("currency").HasDefaultValue("MUR");
                entity.Property(e => e.MonthlyBudget).HasColumnName("monthly_budget").HasColumnType("numeric").HasDefaultValue(0);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.User).WithMany(u => u.Wallets).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TransactionCategory>(entity =>
            {
                entity.ToTable("transaction_categories");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.Name).HasColumnName("name").IsRequired();
                entity.HasIndex(e => e.Name).IsUnique();
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.ToTable("transactions");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.WalletId).HasColumnName("wallet_id").IsRequired();
                entity.Property(e => e.CategoryId).HasColumnName("category_id").IsRequired();
                entity.Property(e => e.Type).HasColumnName("type").IsRequired();
                entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric").IsRequired();
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.Status).HasColumnName("status").HasDefaultValue("completed");
                entity.Property(e => e.TransactionDate).HasColumnName("transaction_date").HasDefaultValueSql("CURRENT_DATE");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.Wallet).WithMany(w => w.Transactions).HasForeignKey(e => e.WalletId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Category).WithMany(c => c.Transactions).HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.SetNull);
            });

            // ==================== LOANS ====================
            modelBuilder.Entity<Loan>(entity =>
            {
                entity.ToTable("loans");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric").IsRequired();
                entity.Property(e => e.InterestRate).HasColumnName("interest_rate").HasColumnType("numeric");
                entity.Property(e => e.Status).HasColumnName("status").HasDefaultValue("submitted");
                entity.Property(e => e.Name).HasColumnName("name");
                entity.Property(e => e.Provider).HasColumnName("provider");
                entity.Property(e => e.RemainingBalance).HasColumnName("remaining_balance").HasColumnType("numeric");
                entity.Property(e => e.MonthlyPayment).HasColumnName("monthly_payment").HasColumnType("numeric");
                entity.Property(e => e.NextPaymentDate).HasColumnName("next_payment_date");
                entity.Property(e => e.Progress).HasColumnName("progress").HasDefaultValue(0);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.User).WithMany(u => u.Loans).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<LoanDocument>(entity =>
            {
                entity.ToTable("loan_documents");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.LoanId).HasColumnName("loan_id");
                entity.Property(e => e.FileUrl).HasColumnName("file_url").IsRequired();
                entity.Property(e => e.DocumentType).HasColumnName("document_type");
                entity.Property(e => e.UploadedAt).HasColumnName("uploaded_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.Loan).WithMany(l => l.LoanDocuments).HasForeignKey(e => e.LoanId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<LoanStatusHistory>(entity =>
            {
                entity.ToTable("loan_status_history");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.LoanId).HasColumnName("loan_id");
                entity.Property(e => e.Status).HasColumnName("status").IsRequired();
                entity.Property(e => e.ChangedAt).HasColumnName("changed_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.Loan).WithMany(l => l.StatusHistory).HasForeignKey(e => e.LoanId).OnDelete(DeleteBehavior.Cascade);
            });

            // ==================== INSURANCES ====================
            modelBuilder.Entity<Insurance>(entity =>
            {
                entity.ToTable("insurances");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.PolicyNumber).HasColumnName("policy_number").IsRequired();
                entity.Property(e => e.Premium).HasColumnName("premium").HasColumnType("numeric");
                entity.Property(e => e.StartDate).HasColumnName("start_date");
                entity.Property(e => e.EndDate).HasColumnName("end_date");
                entity.Property(e => e.Coverage).HasColumnName("coverage").HasColumnType("numeric");
                entity.Property(e => e.Type).HasColumnName("type");
                entity.Property(e => e.Provider).HasColumnName("provider");
                entity.Property(e => e.Beneficiaries).HasColumnName("beneficiaries");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

                entity.HasIndex(e => e.PolicyNumber).IsUnique();
                entity.HasOne(e => e.User).WithMany(u => u.Insurances).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<InsuranceDocument>(entity =>
            {
                entity.ToTable("insurance_documents");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.InsuranceId).HasColumnName("insurance_id");
                entity.Property(e => e.FileUrl).HasColumnName("file_url").IsRequired();
                entity.Property(e => e.DocumentType).HasColumnName("document_type");
                entity.Property(e => e.UploadedAt).HasColumnName("uploaded_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.Insurance).WithMany(i => i.InsuranceDocuments).HasForeignKey(e => e.InsuranceId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<InsurancePayment>(entity =>
            {
                entity.ToTable("insurance_payments");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.InsuranceId).HasColumnName("insurance_id");
                entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric").IsRequired();
                entity.Property(e => e.PaidAt).HasColumnName("paid_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.Insurance).WithMany(i => i.InsurancePayments).HasForeignKey(e => e.InsuranceId).OnDelete(DeleteBehavior.Cascade);
            });

            // ==================== AI PROFILES & RECOMMENDATIONS ====================
            modelBuilder.Entity<AiProfile>(entity =>
            {
                entity.ToTable("ai_profiles");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.RiskScore).HasColumnName("risk_score").HasColumnType("numeric");
                entity.Property(e => e.BehaviorClass).HasColumnName("behavior_class");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.User).WithOne(u => u.AiProfile).HasForeignKey<AiProfile>(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Recommendation>(entity =>
            {
                entity.ToTable("recommendations");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.Title).HasColumnName("title").IsRequired();
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.RecommendationType).HasColumnName("recommendation_type");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.User).WithMany(u => u.Recommendations).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RecommendationLog>(entity =>
            {
                entity.ToTable("recommendation_logs");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.RecommendationId).HasColumnName("recommendation_id");
                entity.Property(e => e.GeneratedAt).HasColumnName("generated_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.Recommendation).WithMany(r => r.RecommendationLogs).HasForeignKey(e => e.RecommendationId).OnDelete(DeleteBehavior.Cascade);
            });

            // ==================== LEARNING ====================
            modelBuilder.Entity<LearningModule>(entity =>
            {
                entity.ToTable("learning_modules");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.Title).HasColumnName("title").IsRequired();
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            });

            modelBuilder.Entity<LearningProgress>(entity =>
            {
                entity.ToTable("learning_progress");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.ModuleId).HasColumnName("module_id");
                entity.Property(e => e.Progress).HasColumnName("progress").HasColumnType("numeric").HasDefaultValue(0);
                entity.Property(e => e.Completed).HasColumnName("completed").HasDefaultValue(false);
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.User).WithMany(u => u.LearningProgresses).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Module).WithMany(m => m.LearningProgresses).HasForeignKey(e => e.ModuleId).OnDelete(DeleteBehavior.Cascade);
            });

            // ==================== NOTIFICATIONS & REMINDERS ====================
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.ToTable("notifications");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.Title).HasColumnName("title");
                entity.Property(e => e.Message).HasColumnName("message");
                entity.Property(e => e.NotificationType).HasColumnName("notification_type");
                entity.Property(e => e.IsRead).HasColumnName("is_read").HasDefaultValue(false);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.User).WithMany(u => u.Notifications).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Reminder>(entity =>
            {
                entity.ToTable("reminders");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.Message).HasColumnName("message");
                entity.Property(e => e.RemindAt).HasColumnName("remind_at");
                entity.Property(e => e.IsSent).HasColumnName("is_sent").HasDefaultValue(false);

                entity.HasOne(e => e.User).WithMany(u => u.Reminders).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            });

            // ==================== AUDIT, CONSENT, LOGIN ====================
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.ToTable("audit_logs");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.Action).HasColumnName("action").IsRequired();
                entity.Property(e => e.Entity).HasColumnName("entity");
                entity.Property(e => e.EntityId).HasColumnName("entity_id");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            });

            modelBuilder.Entity<LoginAttempt>(entity =>
            {
                entity.ToTable("login_attempts");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.Success).HasColumnName("success");
                entity.Property(e => e.IpAddress).HasColumnName("ip_address");
                entity.Property(e => e.AttemptedAt).HasColumnName("attempted_at").HasDefaultValueSql("now()");
            });

            modelBuilder.Entity<Consent>(entity =>
            {
                entity.ToTable("consents");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.ConsentType).HasColumnName("consent_type");
                entity.Property(e => e.ConsentGiven).HasColumnName("consent_given").HasDefaultValue(false);
                entity.Property(e => e.GivenAt).HasColumnName("given_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.User).WithMany(u => u.Consents).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            });

            // ==================== EXTERNAL ACCOUNTS & PAYMENT TRANSACTIONS ====================
            modelBuilder.Entity<ExternalAccount>(entity =>
            {
                entity.ToTable("external_accounts");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.BankName).HasColumnName("bank_name");
                entity.Property(e => e.AccountNumber).HasColumnName("account_number");
                entity.Property(e => e.AccountType).HasColumnName("account_type");
                entity.Property(e => e.LinkedAt).HasColumnName("linked_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.User).WithMany(u => u.ExternalAccounts).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PaymentTransaction>(entity =>
            {
                entity.ToTable("payment_transactions");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric");
                entity.Property(e => e.TransactionType).HasColumnName("transaction_type");
                entity.Property(e => e.Status).HasColumnName("status");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

                entity.HasOne(e => e.User).WithMany(u => u.PaymentTransactions).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            });

            // ==================== SYSTEM SETTINGS ====================
            modelBuilder.Entity<SystemSetting>(entity =>
            {
                entity.ToTable("system_settings");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
                entity.Property(e => e.Key).HasColumnName("key").IsRequired();
                entity.Property(e => e.Value).HasColumnName("value");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");
            });
        }
    }
}
