using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoG01.Models;

namespace DemoG01.ModelConfigrations
{
    internal class CrewConfigurations : IEntityTypeConfiguration<Crew>

    {
       public void Configure(EntityTypeBuilder<Crew> builder)
        {
            builder .HasKey(c => c.AirCraftId);
            builder.HasOne(ac => ac.AirCraft)
                .WithOne(c => c.Crew).HasForeignKey<Crew>(a => a.AirCraftId);

        }
    }
}
