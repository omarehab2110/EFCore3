using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models
{
    internal class Crew
    {
        public string MajPilot { get; set; }
        public string AssisPilot {  get; set; }

        public string Host1 { get; set; }
        public string Host2 { get; set; }
        
        public int AirCraftId { get; set; }
        public AirCraft AirCraft { get; set; }
    }
}
