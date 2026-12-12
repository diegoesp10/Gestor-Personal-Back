using GestorPersonal.Domain;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Data;

public sealed class GestorDbContext(DbContextOptions<GestorDbContext> options) : DbContext(options)
{
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(GestorDbContext).Assembly);
}
