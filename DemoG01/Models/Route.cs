using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models
{
    internal class Route
    {
        public string Classification { get; set; }
        public int Id { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public int Distance { get; set; }
        public ICollection<AirCraftRoute>AirCraftRoutes { get; set; }
    }
}
