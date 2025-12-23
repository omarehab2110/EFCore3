using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models
{//poco class 
	
	internal class Employee
	{

		public int EmpId { get; set; }

	
		

		public string? EmpName { get; set; }

	
	
		public int? Year { get; set; }
		public int ?Month { get; set; }
		public int ?Day { get; set; }




       
		public string ? Address { get; set; }
		public string ?Gender { get; set; }
		public string? Position { get; set; }

		public string[]? Qualification { get; set; }

		public Airline Airline { get; set; }
		
		//Foreign key
		public int AirlineId { get; set; }



    }
}
