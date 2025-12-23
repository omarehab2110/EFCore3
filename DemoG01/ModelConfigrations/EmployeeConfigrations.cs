using DemoG01.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.ModelConfigrations
{
	internal class EmployeeConfigrations : IEntityTypeConfiguration<Employee>
	{
		public void Configure(EntityTypeBuilder<Employee> modelBuilder)
		{
			//modelBuilder.ToTable("EmployeeTable");
			modelBuilder.HasKey(E => E.EmpId);
			//modelBuilder.Property(E => E.EmpId).UseIdentityColumn(10, 10);

			//modelBuilder.Property(E => E.EmpName).HasColumnName("Employeename")
			//.HasColumnType("varchar").HasMaxLength(50);
			//modelBuilder.Property(E => E.Salary)
			//	//.HasColumnType("decimal(10,2)");
			//	.HasPrecision(10, 2);
			//modelBuilder.ToTable(E => E.HasCheckConstraint("check_employee_age_range", "[Age] between 22 and 40"));

			//modelBuilder.Property(E => E.Email).IsRequired();

			//modelBuilder.Ignore(E => E.Username);
		}
	}
}
