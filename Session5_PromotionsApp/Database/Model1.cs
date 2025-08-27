using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace Session5_PromotionsApp.Database
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("data source=.\\sqlexpress;initial catalog=BelleCroissantLyonnais;integrated security=True;trustservercertificate=True;MultipleActiveResultSets=True;App=EntityFramework")
        {
        }

        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<LoyaltyProgram> LoyaltyPrograms { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Promotion> Promotions { get; set; }
        public virtual DbSet<QuantityBasedRuleDetail> QuantityBasedRuleDetails { get; set; }
        public virtual DbSet<sales_transactions_cleaned> sales_transactions_cleaned { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>()
                .Property(e => e.TotalSpending)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Customer>()
                .Property(e => e.AverageOrderValue)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Customer>()
                .HasMany(e => e.Orders)
                .WithRequired(e => e.Customer)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OrderItem>()
                .Property(e => e.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Order>()
                .Property(e => e.TotalAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Order>()
                .Property(e => e.DiscountAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Order>()
                .HasMany(e => e.OrderItems)
                .WithRequired(e => e.Order)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Product>()
                .Property(e => e.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Product>()
                .Property(e => e.Cost)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Product>()
                .HasMany(e => e.OrderItems)
                .WithRequired(e => e.Product)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Promotion>()
                .Property(e => e.DiscountValue)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Promotion>()
                .Property(e => e.MinimumOrderValue)
                .HasPrecision(10, 2);

            modelBuilder.Entity<QuantityBasedRuleDetail>()
                .Property(e => e.DiscountValue)
                .HasPrecision(10, 2);

            modelBuilder.Entity<sales_transactions_cleaned>()
                .Property(e => e.date)
                .IsUnicode(false);

            modelBuilder.Entity<sales_transactions_cleaned>()
                .Property(e => e.time)
                .IsUnicode(false);

            modelBuilder.Entity<sales_transactions_cleaned>()
                .Property(e => e.price)
                .IsUnicode(false);

            modelBuilder.Entity<sales_transactions_cleaned>()
                .Property(e => e.discount_amount)
                .IsUnicode(false);
        }
    }
}
