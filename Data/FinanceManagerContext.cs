using Microsoft.EntityFrameworkCore;
using FinanceManagerMVC.Models;

public class FinanceManagerContext : DbContext
{
    public FinanceManagerContext(DbContextOptions<FinanceManagerContext> options) : base(options)
    { }
    public DbSet<User> Users { get; set; }
    public DbSet<Income> Incomes { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<SavingsGoal> SavingsGoals { get; set; }

    public DbSet<Category> Categories { get; set; }
}

