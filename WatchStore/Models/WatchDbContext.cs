using Microsoft.EntityFrameworkCore;

namespace WatchStore.Models
{
    public class WatchDbContext : DbContext
    {
        public WatchDbContext(DbContextOptions<WatchDbContext> options)
            : base(options)
        {
        }

        public DbSet<Watch> Watches { get; set; }
        public DbSet<AppUser> Users { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppUser>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<AppUser>().Property(u => u.Role).HasDefaultValue("User");

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Watch)
                .WithMany()
                .HasForeignKey(o => o.WatchID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserID)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}