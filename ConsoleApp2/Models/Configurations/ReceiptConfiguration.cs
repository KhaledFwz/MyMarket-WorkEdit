using ConsoleApp2.Models.Tables;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2.Models.Configurations
{
    public class ReceiptConfiguration : IEntityTypeConfiguration<Receipt>
    {
        public void Configure(EntityTypeBuilder<Receipt> builder)
        {
            builder.HasKey(r => r.Id);
            builder.HasOne(r => r.Payment)
                .WithOne(p => p.Receipt)
                .HasForeignKey<Receipt>(r => r.PaymentId);
        }
    }
}
