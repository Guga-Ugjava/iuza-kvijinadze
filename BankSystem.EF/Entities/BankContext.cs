using Microsoft.EntityFrameworkCore;

namespace BankSystem.EF.Entities;

public class BankContext : DbContext
{
    public BankContext()
    {
    }

    public BankContext(DbContextOptions<BankContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AccountOwner> AccountOwners { get; set; }

    public virtual DbSet<BankAccount> BankAccounts { get; set; }

    public virtual DbSet<AccountCashOperation> AccountCashOperations { get; set; }

    public virtual DbSet<CurrencyCode> CurrencyCodes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        ArgumentNullException.ThrowIfNull(optionsBuilder);
        if (!optionsBuilder.IsConfigured)
        {
            base.OnConfiguring(optionsBuilder);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        base.OnModelCreating(modelBuilder);

        // Configure relationships - the foreign keys and one-to-many relationships
        // are configured via data annotations, we just set the delete behavior here
        modelBuilder.Entity<BankAccount>()
            .HasOne(b => b.AccountOwner)
            .WithMany(o => o.BankAccounts)
            .HasForeignKey(b => b.AccountOwnerId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<BankAccount>()
            .HasOne(b => b.CurrencyCode)
            .WithMany(c => c.BankAccounts)
            .HasForeignKey(b => b.CurrencyCodeId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<AccountCashOperation>()
            .HasOne(a => a.BankAccount)
            .WithMany()
            .HasForeignKey(a => a.BankAccountId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}



