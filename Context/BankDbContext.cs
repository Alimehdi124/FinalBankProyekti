using FinalBank.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalBank.Context;

public class BankDbContext : DbContext
{
    public BankDbContext(DbContextOptions<BankDbContext> options) : base(options)
    {
    }

    public BankDbContext() : base()
    {
    }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=LAPTOP-1QHMBOUE;Initial Catalog=BankDatabase;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True");
        base.OnConfiguring(optionsBuilder);
    }


    public DbSet<User> Users { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Card> Cards { get; set; }
    public DbSet<Branch> Branches { get; set; }
    public DbSet<Loan> Loans { get; set; }
    public DbSet<Investment> Investments { get; set; }
    public DbSet<Beneficiary> Beneficiaries { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Employee> Employees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.UserId);

            entity.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(u => u.Surname)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(u => u.Username)
                .IsUnique();

            entity.Property(u => u.PasswordHash)
                .IsRequired();

            entity.Property(u => u.Email)
                .IsRequired();

            entity.HasIndex(u => u.Email)
                .IsUnique();

            entity.Property(u => u.PhoneNumber)
                .HasMaxLength(15);

            entity.Property(u => u.Address)
                .HasMaxLength(200);

            entity.HasMany(u => u.Accounts)
                .WithOne(a => a.User)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(u => u.Cards)
                .WithOne(c => c.User)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasMany(u => u.Loans)
                .WithOne(l => l.User)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(u => u.Investments)
                .WithOne(i => i.User)
                .HasForeignKey(i => i.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(u => u.Beneficiaries)
                .WithOne(b => b.User)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(u => u.Notifications)
                .WithOne(n => n.User)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(a => a.AccountId);

            entity.Property(a => a.AccountNumber)
                .IsRequired()
                .HasMaxLength(20);

            entity.HasIndex(a => a.AccountNumber)
                .IsUnique();

            entity.Property(a => a.Balance)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.Property(a => a.AccountType)
                .HasMaxLength(10);

            entity.Property(a => a.OverdraftLimit)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);

            entity.HasOne(a => a.User)
                .WithMany(u => u.Accounts)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a => a.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(a => a.Transactions)
                .WithOne(t => t.FromAccount)
                .HasForeignKey(t => t.FromAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(a => a.Cards)
                .WithOne(c => c.Account)
                .HasForeignKey(c => c.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(t => t.TransactionId);

            entity.Property(t => t.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.Property(t => t.TransactionType)
                .IsRequired()
                .HasMaxLength(10);

            entity.Property(t => t.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Completed");

            entity.HasOne(t => t.FromAccount)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.FromAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.ToAccount)
                .WithMany()
                .HasForeignKey(t => t.ToAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Card>(entity =>
        {
            entity.HasKey(c => c.CardId);

            entity.Property(c => c.CardNumber)
                .IsRequired()
                .HasMaxLength(16);

            entity.HasIndex(c => c.CardNumber)
                .IsUnique();

            entity.Property(c => c.CardHolderName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(c => c.CVV)
                .IsRequired()
                .HasMaxLength(3);

            entity.Property(c => c.CardType)
                .HasMaxLength(10);

            entity.Property(c => c.DailyLimit)
                .HasColumnType("decimal(18,2)");

            entity.HasOne(c => c.User)
                .WithMany(u => u.Cards)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(c => c.Account)
                .WithMany(a => a.Cards)
                .HasForeignKey(c => c.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        
        modelBuilder.Entity<Branch>(entity =>
        {
            entity.HasKey(b => b.BranchId);

            entity.Property(b => b.BranchName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(b => b.Address)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(b => b.PhoneNumber)
                .IsRequired()
                .HasMaxLength(15);

            entity.Property(b => b.BranchCode)
                .HasMaxLength(10);

            
            entity.HasMany(b => b.Accounts)
                .WithOne(a => a.Branch)
                .HasForeignKey(a => a.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(b => b.Employees)
                .WithOne(e => e.Branch)
                .HasForeignKey(e => e.BranchId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        
        modelBuilder.Entity<Loan>(entity =>
        {
            entity.HasKey(l => l.LoanId);

            entity.Property(l => l.LoanAmount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.Property(l => l.InterestRate)
                .IsRequired()
                .HasColumnType("decimal(5,2)");

            entity.Property(l => l.LoanType)
                .IsRequired()
                .HasMaxLength(15);

            entity.Property(l => l.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Active");

            entity.Property(l => l.RemainingBalance)
                .HasColumnType("decimal(18,2)");

            
            entity.HasOne(l => l.User)
                .WithMany(u => u.Loans)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(l => l.Account)
                .WithMany()
                .HasForeignKey(l => l.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        
        modelBuilder.Entity<Investment>(entity =>
        {
            entity.HasKey(i => i.InvestmentId);

            entity.Property(i => i.InvestmentAmount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.Property(i => i.ExpectedReturnRate)
                .IsRequired()
                .HasColumnType("decimal(5,2)");

            entity.Property(i => i.InvestmentType)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(i => i.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Active");

            
            entity.HasOne(i => i.User)
                .WithMany(u => u.Investments)
                .HasForeignKey(i => i.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(i => i.Account)
                .WithMany()
                .HasForeignKey(i => i.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        
        modelBuilder.Entity<Beneficiary>(entity =>
        {
            entity.HasKey(b => b.BeneficiaryId);

            entity.Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(b => b.AccountNumber)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(b => b.BankCode)
                .HasMaxLength(10);

            entity.Property(b => b.BankName)
                .HasMaxLength(50);

            entity.Property(b => b.BeneficiaryType)
                .HasMaxLength(10);

            
            entity.HasOne(b => b.User)
                .WithMany(u => u.Beneficiaries)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(n => n.NotificationId);

            entity.Property(n => n.Message)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(n => n.NotificationType)
                .HasMaxLength(20);

            
            entity.HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(a => a.AuditLogId);

            entity.Property(a => a.Action)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(a => a.TableName)
                .IsRequired()
                .HasMaxLength(50);
        });

        
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Surname)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Position)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Salary)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            
            entity.HasOne(e => e.Branch)
                .WithMany(b => b.Employees)
                .HasForeignKey(e => e.BranchId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        base.OnModelCreating(modelBuilder);
    }
}