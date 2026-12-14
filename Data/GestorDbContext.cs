using GestorPersonal.Domain;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Data;

public sealed class GestorDbContext(DbContextOptions<GestorDbContext> options) : DbContext(options)
{
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<ExpenseReceipt> Receipts => Set<ExpenseReceipt>();
    public DbSet<Refuel> Refuels => Set<Refuel>();
    public DbSet<Income> Incomes => Set<Income>();
    public DbSet<Transfer> Transfers => Set<Transfer>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(GestorDbContext).Assembly);
}
