using ExpenseTrackerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Expense> Expenses => Set<Expense>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(category =>
        {
            category.Property(c => c.Name).HasMaxLength(50);

            category.HasIndex(c => c.Name).IsUnique();

            category.HasData(
                new Category { Id = 1, Name = "Yemek" },
                new Category { Id = 2, Name = "Ulaşım" },
                new Category { Id = 3, Name = "Fatura" },
                new Category { Id = 4, Name = "Eğlence" });
        });

        modelBuilder.Entity<Expense>(expense =>
        {
            expense.Property(e => e.Amount).HasPrecision(18, 2);
            expense.Property(e => e.Description).HasMaxLength(200);

            expense.HasOne(e => e.Category)
                .WithMany()
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            expense.HasIndex(e => e.Date);
        });
    }
}
