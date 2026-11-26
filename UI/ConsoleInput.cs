using LibraryManagementSystem.Models;
using System.Text;

namespace LibraryManagementSystem.UI;

// Reads and validates keyboard input.
public static class ConsoleInput
{
    // The word that cancels the current form.
    private const string CancelWord = "/cancel";

    // Reads one line, handling closed input and cancellation.
    private static string ReadLine()
    {
        string line = Console.ReadLine() ?? throw new EndOfStreamException();

        if (line.Trim().Equals(CancelWord, StringComparison.OrdinalIgnoreCase))
            throw new OperationCanceledException();

        return line;
    }

    // Reads a menu choice.
    public static string Choice()
    {
        Console.Write("Choose an option: ");
        return ReadLine().Trim();
    }

    // Repeats a prompt until the value passes validation.
    public static string Ask(string label, Func<string, string> validate)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            try
            {
                return validate(ReadLine());
            }
            catch (LibraryException ex)
            {
                Console.WriteLine($"  {ex.Message}");
            }
        }
    }

    // Reads text that cannot be empty.
    public static string Required(string label) => Ask(label, v => Guard.Text(v, label));

    // Reads a new value, keeping the current one if the input is blank.
    public static string Optional(string label, string current, Func<string, string> validate) =>
        Ask($"{label} [{current}]", v => string.IsNullOrWhiteSpace(v) ? current : validate(v));

    // Reads a valid publication year, optionally keeping the current one.
    public static int Year(int? current = null)
    {
        string label = current is null ? "Publication year" : $"Publication year [{current}]";

        string result = Ask(label, v =>
        {
            if (current is not null && string.IsNullOrWhiteSpace(v))
                return current.Value.ToString();
            if (!int.TryParse(v.Trim(), out int year))
                throw new LibraryException("Enter the year as a whole number.");
            return Guard.Year(year).ToString();
        });

        return int.Parse(result);
    }

    // Reads a password and hides it with asterisks when possible.
    public static string Password(string label)
    {
        Console.Write($"{label}: ");

        // Redirected input cannot be read key by key.
        if (Console.IsInputRedirected)
            return ReadLine();

        StringBuilder password = new();
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Enter)
                break;

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password.Length--;
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
                Console.Write('*');
            }
        }
        Console.WriteLine();

        string result = password.ToString();
        if (result.Equals(CancelWord, StringComparison.OrdinalIgnoreCase))
            throw new OperationCanceledException();
        return result;
    }

    // Reads a new password twice and checks that both match.
    public static string NewPassword()
    {
        while (true)
        {
            try
            {
                string first = Guard.Password(Password("New password (8+ characters, letters and digits)"));
                if (Password("Confirm password") == first)
                    return first;
                Console.WriteLine("  Passwords do not match.");
            }
            catch (LibraryException ex)
            {
                Console.WriteLine($"  {ex.Message}");
            }
        }
    }

    // Asks a yes-or-no question; only "y" means yes.
    public static bool Confirm(string question)
    {
        Console.Write($"{question} (y/N): ");
        return ReadLine().Trim().Equals("y", StringComparison.OrdinalIgnoreCase);
    }

    // Waits for Enter before continuing.
    public static void Pause()
    {
        Console.Write("\nPress Enter to continue...");
        ReadLine();
    }
}