using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WealthFy.Domain.Entities;

namespace WealthFy.Infrastructure.Persistence
{
    public class AppDbContext :IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }
        public DbSet<Portfolio> Portfolios { get; set; } = null!;
        public DbSet<PortfolioItem> PortfolioItems { get; set; } = null!;
        public DbSet<Asset> Assets { get; set; } = null!;
        public DbSet<AssetPriceHistory> AssetPriceHistories { get; set; } = null!;
        public DbSet<Simulation> Simulations { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Portfolio>()
                .Property(p => p.Currency)
                .HasConversion<string>();

            modelBuilder.Entity<Asset>()
                .Property(a => a.Type)
                .HasConversion<string>();

            modelBuilder.Entity<Asset>()
                .Property(a => a.QuoteCurrency)
                .HasConversion<string>();

            modelBuilder.Entity<Simulation>()
                .Property(s => s.Type)
                .HasConversion<string>();

            modelBuilder.Entity<PortfolioItem>()
                .HasOne(pi => pi.Portfolio)
                .WithMany(p => p.Items)
                .HasForeignKey(pi => pi.PortfolioId)
                .OnDelete(DeleteBehavior.Cascade);  

            modelBuilder.Entity<PortfolioItem>()
                .HasOne(pi => pi.Asset)
                .WithMany(a => a.PortfolioItems)
                .HasForeignKey(pi => pi.AssetId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Simulation>()
                .HasOne(s => s.Portfolio)
                .WithMany()  
                .HasForeignKey(s => s.PortfolioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Simulation>()
                .HasOne(s => s.User)
                .WithMany(u => u.Simulations)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AssetPriceHistory>()
                .HasOne(ph => ph.Asset)
                .WithMany()  
                .HasForeignKey(ph => ph.AssetId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AssetPriceHistory>()
                .HasIndex(ph => new { ph.AssetId, ph.Date })
                .IsUnique();

            modelBuilder.Entity<Asset>()
                .HasIndex(a => a.Symbol)
                .IsUnique();

            // Identity tabloları zaten base'te var
        }
    }

}
