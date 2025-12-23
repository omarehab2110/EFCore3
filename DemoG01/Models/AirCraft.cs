using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models
{
    internal class AirCraft
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public int Capacity { get; set; }

        public Airline Airline { get; set; }
        //Foreign key
        public int AirlineId { get; set; }

        public ICollection<AirCraftRoute>AirCraftRoutes { get; set; }

        public Crew Crew { get; set; }
    }
}
