using Madely.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Madely.Infrastructure.Configurations
{
    public class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Customer)
                   .WithOne(x => x.Cart)
                   .HasForeignKey<Cart>(x => x.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.CustomerId)
                   .IsUnique();
        }
    }
}
