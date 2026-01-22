using ConsoleApp2.Models.Tables;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2.Models.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasOne(o => o.Order)
                .WithMany(c => c.OrderItems)
                .HasForeignKey(o => o.OrderId);

            builder.HasOne(p => p.Product)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(o => o.ProductId);
        }
    }
}
