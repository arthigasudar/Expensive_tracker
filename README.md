# C# CLI Expense Tracker

A menu-driven terminal application built in C# to help track personal expenses. This application demonstrates core C# skills including object-oriented programming, data structures, and file I/O using JSON serialization.

## Features
- **Add an Expense**: Record new expenses with a description, amount, and category. Expenses automatically record the current date.
- **View All Expenses**: Display a complete list of entered expenses.
- **Filter by Category**: Filter your expenses to view only those within a specific category.
- **View Total Spend**: Calculate and view the total amount spent across all expenses.
- **Delete an Expense**: Remove a specific expense securely using its ID.
- **Persistent Storage**: All actions are automatically saved to `expenses.json`.

## Technical Details
- Built as a **.NET 8.0 Console Application**.
- Utilizes `System.Text.Json` for loading and persisting data to a JSON file.
- Uses **LINQ** for efficient list filtering and aggregation.
- Implements robust input validation and `try/catch` exception handling.
- Employs `appsettings.json` via the `Microsoft.Extensions.Configuration` library to manage application variables natively.

## Project Structure
- `Program.cs` - The entry point containing the main menu loop and CLI interactions.
- `Models/Expense.cs` - The entity class defining properties for an individual expense.
- `Services/ExpenseService.cs` - The service that handles core business logic and interactions with `expenses.json`.
- `appsettings.json` - Configuration settings file defining environment variables.

## How to Run

1. Make sure you have the [.NET 8.0 SDK](https://dotnet.microsoft.com/download) installed.
2. Open a terminal (PowerShell or Command Prompt).
3. Navigate to the project folder.
4. Run the project with the following command:
   ```bash
   dotnet run
   ```

*(Note: The first time you use the `dotnet run` command after installing the SDK, it prints a "Welcome to .NET!" telemetry message while restoring the required packages in the background. After it finishes, the main application menu will appear. Subsequent executions will be instantaneous!)*
