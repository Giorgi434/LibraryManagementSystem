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
    // Starts the application asynchronously.
    private static async Task<int> Main()
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;

            string dataPath = Path.Combine(
                Environment.CurrentDirectory,
                "AppData",
                "library.json");

            IPasswordHasher hasher = new PasswordHasher();

            // Loads or creates library data asynchronously.
            LibraryContext context = await LibraryContext.CreateAsync(
                new JsonDataStore(dataPath),
                hasher);

            IAuthService auth =
                new AuthService(context, hasher);

            IBookService books =
                new BookService(context);

            ILoanService loans =
                new LoanService(context, books);

            IBlacklistService blacklist =
                new BlacklistService(context);

            if (context.IsFirstRun)
            {
                Console.WriteLine(
                    $"First run: {context.Data.Books.Count} books were loaded.");

                Console.WriteLine(
                    $"Administrator ID: ADM-0001   Password: {DataSeeder.DefaultAdminPassword}");

                Console.WriteLine(
                    "Please change this password after logging in.");
            }

            // Runs the main menu asynchronously.
            await new MainMenu(
                auth,
                books,
                loans,
                blacklist).ShowAsync();

            Console.WriteLine("Goodbye!");

            return 0;
        }
        catch (EndOfStreamException)
        {
            return 0;
        }
        catch (LibraryException ex)
        {
            Console.WriteLine(
                $"Startup or storage error: {ex.Message}");

            return 1;
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Unexpected error: {ex.Message}");

            return 1;
        }
    }
}