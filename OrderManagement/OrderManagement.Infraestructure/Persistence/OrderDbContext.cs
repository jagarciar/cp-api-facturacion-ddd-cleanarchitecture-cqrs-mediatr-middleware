using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Infraestructure.Persistence
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.OrderNumber).IsRequired();
                entity.HasIndex(e => e.OrderNumber).IsUnique();

                entity.HasMany(e => e.OrderItems)
                      .WithOne()
                      .HasForeignKey("OrderId");

                entity.Navigation(e => e.OrderItems).UsePropertyAccessMode(PropertyAccessMode.Field);
            });

        }
    }
}
