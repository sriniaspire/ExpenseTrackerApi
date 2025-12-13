using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ExpenseTracker.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            // Use your connection string here (same as in Program.cs)
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=Expensetracker;Username=postgres;Password=Aspire@123");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
