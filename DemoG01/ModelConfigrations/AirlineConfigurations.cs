using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoG01.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DemoG01.ModelConfigrations
{
    internal class AirlineConfigurations : IEntityTypeConfiguration<Airline>
    {
        public void Configure(EntityTypeBuilder<Airline> builder)
        {

            //Relations
            builder.HasMany(a => a.Employees)
              .WithOne(e => e.Airline)
              .HasForeignKey(e => e.AirlineId);

            builder.HasMany(a=>a.Transactions)
                .WithOne(t=>t.Airline)
                .HasForeignKey(t=>t.AirlineId);

            builder.HasMany(a => a.AirCrafts)
                .WithOne(ac => ac.Airline)
                .HasForeignKey(ac => ac.AirlineId);



            //Configurations

            builder.HasKey(x => x.Id);

            builder.Property(x => x.PhoneNumbers)
                   .IsRequired()
                   .HasMaxLength(15);      
        }
    }
}
