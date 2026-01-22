using ConsoleApp2.Models.Tables;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2.Models.Configurations
{
    internal class Payment_MethodConfiguration : IEntityTypeConfiguration<Payment_method>
    {
        public void Configure(EntityTypeBuilder<Payment_method> builder)
        {
            builder.HasKey(pm => pm.Id);

            builder.Property(pm => pm.MethodName)
                .IsRequired()
                .HasMaxLength(50);
                
        }
    }
}
