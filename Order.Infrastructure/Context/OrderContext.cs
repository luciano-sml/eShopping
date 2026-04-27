using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using Ordering.Domain;
using Ordering.Domain.OrderAggregate;

namespace Ordering.Infrastructure.Context
{
    public class OrderContext : DbContext
    {
        public OrderContext(DbContextOptions<OrderContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderContext)
                .Assembly);
            // Fluent API configurations (optional, if needed to supplement conventions)

           /* // Example: ensure Name fields have a max length and are required
            modelBuilder.Entity<Order>()
                .Property(o => o.BuyerId)
                .IsRequired()
                .HasMaxLength(100);
            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.OrderId)
                .IsRequired()
                .HasMaxLength(50);
            modelBuilder.Entity<OrderItem>()
               .Property(oi => oi.ProductId)
               .IsRequired()
               .HasMaxLength(50);*/


            
        }
    }
}
