using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ExpenseTracker.Models;

namespace ExpenseTracker.Services
{
    public class ExpenseService
    {
        private readonly string _filePath;
        private List<Expense> _expenses;

        public ExpenseService(string filePath)
        {
            _filePath = filePath;
            _expenses = new List<Expense>();
            LoadExpenses();
        }

        private void LoadExpenses()
        {
            if (File.Exists(_filePath))
            {
                try
                {
                    string json = File.ReadAllText(_filePath);
                    _expenses = JsonSerializer.Deserialize<List<Expense>>(json) ?? new List<Expense>();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading expenses: {ex.Message}");
                    _expenses = new List<Expense>();
                }
            }
        }

        private void SaveExpenses()
        {
            try
            {
                string json = JsonSerializer.Serialize(_expenses, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving expenses: {ex.Message}");
            }
        }

        public void AddExpense(string description, decimal amount, string category)
        {
            int newId = _expenses.Any() ? _expenses.Max(e => e.Id) + 1 : 1;
            
            var expense = new Expense
            {
                Id = newId,
                Description = description,
                Amount = amount,
                Category = category,
                RecordedDate = DateTime.Now
            };

            _expenses.Add(expense);
            SaveExpenses();
            Console.WriteLine("Expense added successfully.");
        }

        public IEnumerable<Expense> GetAllExpenses()
        {
            return _expenses;
        }

        public IEnumerable<Expense> GetExpensesByCategory(string category)
        {
            return _expenses.Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        public decimal GetTotalSpend()
        {
            return _expenses.Sum(e => e.Amount);
        }

        public bool DeleteExpense(int id)
        {
            var expense = _expenses.FirstOrDefault(e => e.Id == id);
            if (expense != null)
            {
                _expenses.Remove(expense);
                SaveExpenses();
                return true;
            }
            return false;
        }
    }
}
