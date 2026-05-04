using System;
using System.Linq;
using ExpenseTracker.Services;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace ExpenseTracker
{
    class Program
    {
        static void Main(string[] args)
        {
            // Set up configuration to use appsettings.json
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

            IConfigurationRoot configuration = builder.Build();
            
            // Read filepath from environment / appsettings
            string filePath = configuration["Settings:ExpensesFilePath"] ?? "expenses.json";

            ExpenseService expenseService = new ExpenseService(filePath);
            
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("========================");
                Console.WriteLine("   Expense Tracker      ");
                Console.WriteLine("========================");
                Console.WriteLine("1. Add an Expense");
                Console.WriteLine("2. View All Expenses");
                Console.WriteLine("3. Filter by Category");
                Console.WriteLine("4. View Total Spend");
                Console.WriteLine("5. Delete an Expense");
                Console.WriteLine("6. Exit");
                Console.WriteLine("========================");
                Console.Write("Select an option (1-6): ");

                var input = Console.ReadLine();

                try
                {
                    switch (input)
                    {
                        case "1":
                            AddExpense(expenseService);
                            break;
                        case "2":
                            ViewAllExpenses(expenseService);
                            break;
                        case "3":
                            FilterByCategory(expenseService);
                            break;
                        case "4":
                            ViewTotalSpend(expenseService);
                            break;
                        case "5":
                            DeleteExpense(expenseService);
                            break;
                        case "6":
                            running = false;
                            Console.WriteLine("Exiting application...");
                            break;
                        default:
                            Console.WriteLine("Invalid option. Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to return to the main menu...");
                    Console.ReadKey();
                }
            }
        }

        static void AddExpense(ExpenseService service)
        {
            Console.Clear();
            Console.WriteLine("--- Add New Expense ---");

            Console.Write("Enter Description: ");
            string description = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(description))
            {
                Console.WriteLine("Description cannot be empty.");
                return;
            }

            Console.Write("Enter Amount: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount. Must be a positive decimal number.");
                return;
            }

            Console.Write("Enter Category: ");
            string category = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(category))
            {
                Console.WriteLine("Category cannot be empty.");
                return;
            }

            service.AddExpense(description, amount, category);
        }

        static void ViewAllExpenses(ExpenseService service)
        {
            Console.Clear();
            Console.WriteLine("--- All Expenses ---");
            
            var expenses = service.GetAllExpenses().ToList();
            if (!expenses.Any())
            {
                Console.WriteLine("No expenses found.");
                return;
            }

            foreach (var expense in expenses)
            {
                Console.WriteLine($"[{expense.Id}] {expense.RecordedDate.ToShortDateString()} - {expense.Category}: {expense.Description} -> ${expense.Amount:F2}");
            }
        }

        static void FilterByCategory(ExpenseService service)
        {
            Console.Clear();
            Console.WriteLine("--- Filter by Category ---");
            Console.Write("Enter Category to filter by: ");
            string category = Console.ReadLine() ?? string.Empty;

            var expenses = service.GetExpensesByCategory(category).ToList();
            if (!expenses.Any())
            {
                Console.WriteLine($"No expenses found for category: {category}");
                return;
            }

            foreach (var expense in expenses)
            {
                Console.WriteLine($"[{expense.Id}] {expense.RecordedDate.ToShortDateString()} - {expense.Category}: {expense.Description} -> ${expense.Amount:F2}");
            }
        }

        static void ViewTotalSpend(ExpenseService service)
        {
            Console.Clear();
            Console.WriteLine("--- Total Spend Summary ---");
            decimal total = service.GetTotalSpend();
            Console.WriteLine($"Total Spend: ${total:F2}");
        }

        static void DeleteExpense(ExpenseService service)
        {
            Console.Clear();
            Console.WriteLine("--- Delete Expense ---");
            Console.Write("Enter Expense ID to delete: ");
            
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID format.");
                return;
            }

            bool result = service.DeleteExpense(id);
            if (result)
            {
                Console.WriteLine("Expense deleted successfully.");
            }
            else
            {
                Console.WriteLine("Expense not found.");
            }
        }
    }
}
