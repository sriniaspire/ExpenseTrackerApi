using Microsoft.EntityFrameworkCore;
using ExpenseTracker.Models;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;


namespace ExpenseTracker.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ExpenseRecordModel> ExpenseRecords { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ExpenseRecordModel>(eb =>
            {
                eb.HasKey(e => e.Id);
                eb.Property(e => e.Date).HasColumnType("date");
                eb.Property(e => e.Description).HasMaxLength(200).IsRequired();
                eb.Property(e => e.Category).HasMaxLength(100).IsRequired();
                eb.Property(e => e.Amount).HasColumnType("numeric(18,2)").IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}