using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models
{
    internal class AirCraftRoute
    {
        public int AirCraftID { get; set; }
        public int RouteID { get; set; }
        public int NumOfPassengers { get; set; }
        public decimal Price { get; set; }
        public string Departure { get; set; }
        public string Arrival { get; set; }
        public decimal Duration { get; set; }

        public Route Route { get; set; }
        public AirCraft  AirCraft {  get; set; }
    
    }
}
