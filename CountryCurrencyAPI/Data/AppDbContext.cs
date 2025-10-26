using Microsoft.EntityFrameworkCore;
using CountryCurrencyAPI.Models;

namespace CountryCurrencyAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Country> Countries { get; set; }
        public DbSet<RefreshMetadata> RefreshMetadata { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Country>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<Country>()
                .Property(c => c.ExchangeRate)
                .HasPrecision(18, 6);

            modelBuilder.Entity<Country>()
                .Property(c => c.EstimatedGdp)
                .HasPrecision(18, 2);
        }
    }
}