
using DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DAL.Data
{
    public class DataContext: IdentityDbContext<User>
    {
        public DataContext(DbContextOptions<DataContext> options)
            : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<PriceHistory> PriceHistories { get; set; }
        public DbSet<PricingRule> PricingRules { get; set; }
        public DbSet<Products> Products { get; set; }
        public DbSet<ProductViews> ProductViews { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<PromotionAction> PromotionActions { get; set; }
        public DbSet<PromotionCondition> PromotionConditions { get; set; }
        public DbSet<PromotionType> PromotionTypes { get; set; }
        public DbSet<RuleAction> RuleActions { get; set; }
        public DbSet<RuleCondition> RuleConditions { get; set; }
        public DbSet<UserPoints> UserPoints { get; set; }
        public DbSet<PromotionProduct> PromotionProducts { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<PricingLog> PricingLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<OrderItem>()
                .HasKey(x => new { x.OrderId, x.ProductId });

            builder.Entity<OrderItem>()
                .HasOne(x => x.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(x => x.OrderId);

            builder.Entity<OrderItem>()
                .HasOne(x => x.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(x => x.ProductId);

            builder.Entity<PromotionProduct>()
                .HasKey(pp => new { pp.PromotionId, pp.ProductId });

            builder.Entity<PromotionProduct>()
                .HasOne(pp => pp.Promotion)
                .WithMany(p => p.PromotionProducts)
                .HasForeignKey(pp => pp.PromotionId);

            builder.Entity<PromotionProduct>()
                .HasOne(pp => pp.Product)
                .WithMany(p => p.PromotionProducts)
                .HasForeignKey(pp => pp.ProductId);

            builder.Entity<Category>()
                .HasOne(c => c.Parent)
                .WithMany(c => c.Children)
                .HasForeignKey(c => c.ParentId);

            builder.Entity<Products>()
                .HasIndex(p => p.Sku)
                .IsUnique();
            foreach (var relationship in builder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.NoAction;
            }
        }
    }
}
