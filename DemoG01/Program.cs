using DemoG01.DatabaseContext;
using DemoG01.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace DemoG01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using CompanyDbContext context = new CompanyDbContext();//open connection with db 

            Console.WriteLine("=== Airline Management System - CRUD Operations ===\n");

            // 1️ Insert a new airline named "EgyptAir"
            Console.WriteLine("1. Inserting new airline 'EgyptAir'...");
            var egyptAir = new Airline
            {
                Id=1,
                Name = "EgyptAir",
                ContactPerson = "Ahmed Ali",
                Address = "Cairo",
                PhoneNumbers = new string[] { "0123456789", "0113654789" }
            };

            context.Airlines.Add(egyptAir);
            context.SaveChanges();
            Console.WriteLine($"   ✓ Airline added with ID: {egyptAir.Id}\n");

            // 2️ Add new aircraft with model "Model01"
            Console.WriteLine("2. Adding new aircraft 'Model01'...");
            var aircraft = new AirCraft
            {
                Model = "Model01",
                Capacity = 180,
                AirlineId = egyptAir.Id
            };

            context.AirCrafts.Add(aircraft);
            context.SaveChanges();
            Console.WriteLine($"   ✓ Aircraft added with ID: {aircraft.Id}, Capacity: {aircraft.Capacity}\n");

            // 3️ Record a new transaction
            Console.WriteLine("3. Recording new transaction...");
            context.Transactions.Add(new Transaction
            {
                Amount = 50000,
                Description = "Tickets",
                AirlineId = egyptAir.Id,
                Date = DateTime.Now
            });
            context.SaveChanges();
            Console.WriteLine("   ✓ Transaction recorded: 50000 LE for Tickets\n");

            // 4️ Select all employees who work in "EgyptAir"
            Console.WriteLine("4. Selecting employees working in EgyptAir...");
            var employees = context.Employees
                .Where(e => e.AirlineId == egyptAir.Id)
                .ToList();

            if (employees.Any())
            {
                Console.WriteLine("   Employees:");
                foreach (var e in employees)
                {
                    Console.WriteLine($"   - {e.EmpName}");
                }
            }
            else
            {
                Console.WriteLine("   No employees found for EgyptAir");
            }
            Console.WriteLine();

            // 5️ Show all transactions for EgyptAir
            Console.WriteLine("5. Showing all transactions for EgyptAir...");
            var transactions = context.Transactions
                .Where(t => t.AirlineId == egyptAir.Id)
                .Select(t => new
                {
                    t.TransactionId,
                    t.Description,
                    t.Amount
                })
                .ToList();

            Console.WriteLine("   Transactions:");
            foreach (var t in transactions)
            {
                Console.WriteLine($"   ID: {t.TransactionId} | {t.Description} | {t.Amount} LE");
            }
            Console.WriteLine();

            // 6️ Total number of employees per airline
            Console.WriteLine("6. Getting total number of employees per airline...");
            var employeeCount = context.Airlines
                .Select(a => new
                {
                    AirlineName = a.Name,
                    Count = a.Employees.Count
                })
                .ToList();

            Console.WriteLine("   Employee Count:");
            foreach (var item in employeeCount)
            {
                Console.WriteLine($"   {item.AirlineName}: {item.Count} employee(s)");
            }
            Console.WriteLine();

            // 7️ Update aircraft capacity to 200
            Console.WriteLine("7. Updating aircraft capacity...");
            Console.WriteLine($"   Old capacity: {aircraft.Capacity}");
            aircraft.Capacity = 200;
            context.SaveChanges();
            Console.WriteLine($"   ✓ New capacity: {aircraft.Capacity}\n");

            // 8️ Delete all transactions older than 2020
            Console.WriteLine("8. Deleting transactions older than 2020...");
            var oldTransactions = context.Transactions
                .Where(t => t.Date.Year < 2020)
                .ToList();

            if (oldTransactions.Any())
            {
                context.Transactions.RemoveRange(oldTransactions);
                context.SaveChanges();
                Console.WriteLine($"   ✓ Deleted {oldTransactions.Count} old transaction(s)\n");
            }
            else
            {
                Console.WriteLine("   No old transactions to delete\n");
            }

            // 9️ Insert a new route from Cairo to Dubai
            Console.WriteLine("9. Inserting new route from Cairo to Dubai...");
            var route = new Route
            {
                Origin = "Cairo",
                Destination = "Dubai",
                Classification = "International",
                Distance = 2400
            };

            context.Routes.Add(route);
            context.SaveChanges();
            Console.WriteLine($"   ✓ Route added with ID: {route.Id}\n");

            // 10 Assign "Model01" aircraft to route
            Console.WriteLine("10. Assigning aircraft 'Model01' to Cairo-Dubai route...");
            context.RouteAircrafts.Add(new AirCraftRoute
            {
                RouteID = route.Id,
                AirCraftID = aircraft.Id,
                Duration = 4,
                Price = 3000,
                Departure = "Cairo",
                Arrival = "Dubai",
                NumOfPassengers = 0
            });
            context.SaveChanges();
            Console.WriteLine("    ✓ Aircraft assigned: Duration 4 hours, Price 3000 LE\n");

            Console.WriteLine("=== All CRUD operations completed successfully! ===");
        }
    }
}
