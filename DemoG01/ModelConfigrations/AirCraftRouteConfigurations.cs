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
    internal class AirCraftRouteConfigurations : IEntityTypeConfiguration<AirCraftRoute>
    {
        public void Configure(EntityTypeBuilder<AirCraftRoute>builder)
        {
           builder.HasKey(sc => new { sc.AirCraftID, sc.RouteID });

           builder.HasOne(a => a.Route)
                 .WithMany(a => a.AirCraftRoutes)
                 .HasForeignKey(r=>r.RouteID);

           builder.HasOne(sc => sc.AirCraft)
                .WithMany(sc=> sc.AirCraftRoutes)
                .HasForeignKey(ac=>ac.AirCraftID);


           
        }
    }
}
