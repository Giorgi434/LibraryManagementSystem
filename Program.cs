using LibraryManagementSystem.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.UI;
using System.Text;

namespace LibraryManagementSystem;

// The application entry point.
internal static class Program
{
    // Connects the components and starts the main menu.
    private static int Main()
    {
        try
        {
            // UTF-8 displays accented names correctly.
            Console.OutputEncoding = Encoding.UTF8;

            // The data file is stored under the folder where the program is started.
            string dataPath = Path.Combine(Environment.CurrentDirectory, "AppData", "library.json");

            // Create the storage and services.
            IPasswordHasher hasher = new PasswordHasher();
            LibraryContext context = new(new JsonDataStore(dataPath), hasher);
            IAuthService auth = new AuthService(context, hasher);
            IBookService books = new BookService(context);
            ILoanService loans = new LoanService(context, books);

            // Show the default administrator login only when it is first created.
            if (context.IsFirstRun)
            {
                Console.WriteLine($"First run: {context.Data.Books.Count} books were loaded.");
                Console.WriteLine($"Administrator ID: ADM-0001   Password: {DataSeeder.DefaultAdminPassword}");
                Console.WriteLine("Please change this password after logging in.");
            }

            new MainMenu(auth, books, loans).Show();
            Console.WriteLine("Goodbye!");
            return 0;
        }
        catch (EndOfStreamException)
        {
            // The input stream was closed, so exit quietly.
            return 0;
        }
        catch (LibraryException ex)
        {
            Console.WriteLine($"Startup or storage error: {ex.Message}");
            return 1;
        }
        catch (Exception ex)
        {
            // Last safety net for unexpected problems.
            Console.WriteLine($"Unexpected error: {ex.Message}");
            return 1;
        }
    }
}