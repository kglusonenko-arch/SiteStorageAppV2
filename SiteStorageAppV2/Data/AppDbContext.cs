using Microsoft.EntityFrameworkCore;
using SiteStorageAppV2.Models;

namespace SiteStorageAppV2.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<SiteItem> Sites { get; set; }
        public DbSet<UserLog> UserLogs { get; set; }
        public DbSet<FavoriteSite> FavoriteSites { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=sites-v2.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(x => x.Login).IsUnique();

            modelBuilder.Entity<FavoriteSite>()
                .HasOne(x => x.User)
                .WithMany(x => x.Favorites)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FavoriteSite>()
                .HasOne(x => x.SiteItem)
                .WithMany(x => x.FavoritedBy)
                .HasForeignKey(x => x.SiteItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserLog>()
                .HasOne(x => x.User)
                .WithMany(x => x.Logs)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}