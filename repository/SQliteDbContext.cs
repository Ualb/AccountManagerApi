using Microsoft.EntityFrameworkCore;
using repository.Entities;

namespace repository;

public class SQliteDbContext: DbContext
{
    public DbSet<CustomerEntity> Customers { get; set; }
    public DbSet<InfoTypeEntity> InfoTypes { get; set; }
    public DbSet<CustomerInfoValueEntity> CustomerInfoValues { get; set; }
    public DbSet<CurrencyEntity> Currencies { get; set; }
    public DbSet<SexEntity> Sexes { get; set; }
    public DbSet<AccountEntity> Accounts { get; set; }
    public DbSet<TransactionTypeEntity> TransactionTypes { get; set; }
    public DbSet<TransactionEntity> Transactions { get; set; }
    public DbSet<TransactionConfirmEntity> TransactionConfirms { get; set; }
    
    public SQliteDbContext(DbContextOptions<SQliteDbContext> options)
        : base(options)
    {
    }
}