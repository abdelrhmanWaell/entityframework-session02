using EFCOREAssignment02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCOREAssignment02.configurations
{
    internal class Eventconfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.ToTable("Events");

            builder.HasKey(E => E.EventId);

            builder.Property(E => E.EventId)
                .UseIdentityColumn(1, 1);


            builder.Property(E => E.Title)
               .HasColumnType("nvarchar(50)")
               .IsRequired();

          

            builder.Property(E => E.StartDate)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.Property(E => E.EndDate)
                .HasColumnType("datetime2");
            





        }
    }
}
