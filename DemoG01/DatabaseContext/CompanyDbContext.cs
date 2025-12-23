using DemoG01.ModelConfigrations;
using DemoG01.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.DatabaseContext
{
	internal class CompanyDbContext :DbContext
	{
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer("Server=.;Database=CompanyG01;Trusted_Connection=true;TrustServerCertificate=true");
		

		}
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			//modelBuilder.ApplyConfiguration<Employee>(new EmployeeConfigrations());
			//modelBuilder.ApplyConfiguration(new DepartmentConfigrations());

			modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
			//automatic aplly fluent api configration in same assembly
			//Implement interface IEntityTypeConfiguration<T>

			//modelBuilder.Entity<Employee>().HasOne(E => E.MangedDepartment).WithOne(D => D.Manager)
			//	.HasForeignKey<Department>(D => D.DeptManagerId).OnDelete(DeleteBehavior.Restrict);

			//modelBuilder.Entity<Department>().HasOne(D=>D.Manager).WithOne(E => E.MangedDepartment)
			//	.HasForeignKey<Department>(D => D.DeptManagerId);

			//modelBuilder.Entity<Employee>().HasOne<Department>().WithOne()
			//	.HasForeignKey<Department>(D => D.DeptManagerId);

			//modelBuilder.Entity<Address>().ToTable("EmployeeTable").HasKey(A=>A.EmpId);

			//modelBuilder.Entity<Employee>().HasOne(E => E.EmpAddress).WithOne(A => A.Employee)
			//	.HasForeignKey<Address>(A=>A.EmpId);

			//modelBuilder.Entity<Employee>().OwnsOne(E => E.Address	);

			//modelBuilder.Entity<Employee>()
			//	.HasOne(E=>E.EmployeeDepartment)
			//	.WithMany(D => D.Employees)
			//	.HasForeignKey(E => E.DepartmentId)
			//	.OnDelete(DeleteBehavior.Restrict);


			//modelBuilder.Entity<Student>().HasMany(C => C.Courses).WithMany(S => S.Students)
			//	.UsingEntity(rt =>
			//	{
			//		rt.ToTable("studentcourse");
			//		rt.Property<int>("Grade");
			//	});
			//modelBuilder.Entity<StudentCourse>()
			//	.HasKey(Sc => new
			//	{
			//		Sc.Stdid,
			//		Sc.CrsId
			//	});

			#region Employee
			//modelBuilder.Entity<Employee>().ToTable("EmployeeTable");
			//modelBuilder.Entity<Employee>().HasKey(E => E.EmpId);
			//modelBuilder.Entity<Employee>().Property(E => E.EmpId).UseIdentityColumn(10, 10);
			//modelBuilder.Entity<Employee>().Property(E => E.EmpName).HasColumnName("Employeename")
			//	.HasColumnType("varchar").HasMaxLength(50);
			//modelBuilder.Entity<Employee>().Property(E => E.Salary)
			//	//.HasColumnType("decimal(10,2)");
			//	.HasPrecision(10, 2);
			//modelBuilder.Entity<Employee>().ToTable(E => E.HasCheckConstraint("check_employee_age_range", "[Age] between 22 and 40"));

			//modelBuilder.Entity<Employee>().Property(E => E.Email).IsRequired();

			//modelBuilder.Entity<Employee>().Ignore(E => E.Username);
			#endregion

			#region DEpartment
			//		modelBuilder.Entity<Department>(D =>
			//{
			//	D.ToTable("Departments", "Sales");
			//	D.HasKey(d => d.DeptId);
			//	D.Property(d => d.DeptId).UseIdentityColumn(10, 10);

			//	D.Property(D => D.DeptName).HasColumnName("DepartmentName")
			//	.HasColumnType("varchar").HasMaxLength(50).IsRequired(false).HasDefaultValue("Hr");

			//	D.Property(D => D.DateOfCreation).HasAnnotation("Datatype", "Datetime")
			//	.HasDefaultValueSql("getdate()");//datetime.Now "Migration

			//	D.Ignore(D => D.Serial); 
			#endregion

		}

		public DbSet<Employee> Employees { get; set; }
		public DbSet<Airline> Airlines { get; set; }
		public DbSet<AirCraft> AirCrafts { get; set; }
		public DbSet<Transaction>Transactions  { get; set; }
		public DbSet<Route> Routes { get; set; }
		public DbSet<AirCraftRoute> RouteAircrafts { get; set; }

	}
}
