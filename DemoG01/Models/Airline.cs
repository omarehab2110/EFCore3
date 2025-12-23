using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models
{
    internal class Airline
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Address { get; set; }
        public string? ContactPerson { get; set; }
        public string[]? PhoneNumbers { get; set; }

        public ICollection<Employee> Employees { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
        public ICollection<AirCraft> AirCrafts { get; set; }
    }
}
