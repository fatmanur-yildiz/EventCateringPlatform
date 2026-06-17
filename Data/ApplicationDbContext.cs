using Catering.Mvc.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Catering.Mvc.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<CustomizationGroup> CustomizationGroups { get; set; }
        public DbSet<CustomizationOption> CustomizationOptions { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<OrderItemCustomization> OrderItemCustomizations { get; set; }

        public DbSet<SystemLog> SystemLogs { get; set; }

        public DbSet<CatererProfile> CatererProfiles { get; set; }

        public DbSet<MenuItemRating> MenuItemRatings { get; set; }
        public DbSet<CatererRating> CatererRatings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Decimal precision settings
            builder.Entity<MenuItem>()
                .Property(m => m.Price)
                .HasPrecision(18, 2);

            builder.Entity<CustomizationOption>()
                .Property(co => co.AdditionalPrice)
                .HasPrecision(18, 2);

            builder.Entity<Order>()
                .Property(o => o.TotalPrice)
                .HasPrecision(18, 2);

            builder.Entity<OrderItem>()
                .Property(oi => oi.BasePrice)
                .HasPrecision(18, 2);

            builder.Entity<OrderItem>()
                .Property(oi => oi.UnitTotal)
                .HasPrecision(18, 2);

            builder.Entity<OrderItem>()
                .Property(oi => oi.LineTotal)
                .HasPrecision(18, 2);

            builder.Entity<OrderItemCustomization>()
                .Property(oic => oic.AdditionalPrice)
                .HasPrecision(18, 2);

            // MenuItem - Caterer/User relation
            builder.Entity<MenuItem>()
                .HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // CatererProfile - ApplicationUser one-to-one relation
            builder.Entity<CatererProfile>()
                .HasOne(cp => cp.User)
                .WithOne(u => u.CatererProfile)
                .HasForeignKey<CatererProfile>(cp => cp.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // CustomizationGroup - MenuItem relation
            builder.Entity<CustomizationGroup>()
                .HasOne(cg => cg.MenuItem)
                .WithMany(m => m.CustomizationGroups)
                .HasForeignKey(cg => cg.MenuItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // CustomizationOption - CustomizationGroup relation
            builder.Entity<CustomizationOption>()
                .HasOne(co => co.CustomizationGroup)
                .WithMany(cg => cg.Options)
                .HasForeignKey(co => co.CustomizationGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            // Order - User relation
            builder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // OrderItem - Order relation
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // OrderItem - MenuItem relation
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.MenuItem)
                .WithMany()
                .HasForeignKey(oi => oi.MenuItemId)
                .OnDelete(DeleteBehavior.Restrict);

            // OrderItemCustomization - OrderItem relation
            builder.Entity<OrderItemCustomization>()
                .HasOne(oic => oic.OrderItem)
                .WithMany(oi => oi.SelectedCustomizations)
                .HasForeignKey(oic => oic.OrderItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // MenuItemRating relations
            builder.Entity<MenuItemRating>()
                .HasOne(r => r.Order)
                .WithMany()
                .HasForeignKey(r => r.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<MenuItemRating>()
                .HasOne(r => r.OrderItem)
                .WithMany()
                .HasForeignKey(r => r.OrderItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<MenuItemRating>()
                .HasOne(r => r.MenuItem)
                .WithMany()
                .HasForeignKey(r => r.MenuItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<MenuItemRating>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<MenuItemRating>()
                .HasIndex(r => new { r.UserId, r.OrderItemId })
                .IsUnique();

            // CatererRating relations
            builder.Entity<CatererRating>()
                .HasOne(r => r.Order)
                .WithMany()
                .HasForeignKey(r => r.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CatererRating>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CatererRating>()
                .HasOne(r => r.CatererUser)
                .WithMany()
                .HasForeignKey(r => r.CatererUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CatererRating>()
                .HasIndex(r => new { r.UserId, r.OrderId, r.CatererUserId })
                .IsUnique();

            // Global soft delete filters
            builder.Entity<MenuItem>()
                .HasQueryFilter(m => !m.IsDeleted);

            builder.Entity<CustomizationGroup>()
                .HasQueryFilter(cg => !cg.IsDeleted);

            builder.Entity<CustomizationOption>()
                .HasQueryFilter(co => !co.IsDeleted);

            builder.Entity<Order>()
                .HasQueryFilter(o => !o.IsDeleted);

            builder.Entity<OrderItem>()
                .HasQueryFilter(oi => !oi.IsDeleted);

            builder.Entity<OrderItemCustomization>()
                .HasQueryFilter(oic => !oic.IsDeleted);

            builder.Entity<SystemLog>()
                .HasQueryFilter(sl => !sl.IsDeleted);

            builder.Entity<CatererProfile>()
                .HasQueryFilter(cp => !cp.IsDeleted);

            builder.Entity<MenuItemRating>()
                .HasQueryFilter(r => !r.IsDeleted);

            builder.Entity<CatererRating>()
                .HasQueryFilter(r => !r.IsDeleted);
        }
    }
}