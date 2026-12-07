using EFCOREAssignment02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCOREAssignment02.configurations
{
    internal class BadgeConfiguration : IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> builder)
        {
            builder.HasKey(B => B.BadgeId);

            builder.Property(B => B.DateOfIssued)
                .HasDefaultValueSql("GETDATE()");


            builder
                .ToTable(B => B.HasCheckConstraint("CheckTierContraint", "BadgeTier IN ('Standard' , 'VIP')"));

        }
    }
}
