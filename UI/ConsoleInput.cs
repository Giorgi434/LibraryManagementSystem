
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.UI;

// Reads and validates keyboard input.
public static class ConsoleInput
{
    // Word used to cancel the current form.
    private const string CancelWord = "/cancel";

    // Reads one line and checks for cancellation.
    private static string ReadLine()
    {
        string line = Console.ReadLine()
            ?? throw new EndOfStreamException();

        if (line.Trim().Equals(
            CancelWord, StringComparison.OrdinalIgnoreCase))
            throw new OperationCanceledException();

        return line;
    }

    // Reads a menu choice.
    public static string Choice()
    {
        Console.Write("Choose an option: ");
        return ReadLine().Trim();
    }

    // Repeats input until validation succeeds.
    public static string Ask(
        string label,
        Func<string, string> validate)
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

    // Reads required text.
    public static string Required(string label) =>
        Ask(label, v => Guard.Text(v, label));

    // Reads text and keeps the current value if blank.
    public static string Optional(
        string label,
        string current,
        Func<string, string> validate) =>
        Ask($"{label} [{current}]",
            v => string.IsNullOrWhiteSpace(v)
                ? current
                : validate(v));

    // Reads and parses a value with validation.
    private static T AskValue<T>(
        string prompt,
        Func<string, T> parse)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");

            try
            {
                return parse(ReadLine());
            }
            catch (LibraryException ex)
            {
                Console.WriteLine($"  {ex.Message}");
            }
        }
    }

    // Edits optional text; Enter keeps it and '-' clears it.
    public static string? OptionalField(
        string label,
        string? current,
        Func<string, string?> validate) =>
        AskValue<string?>(
            $"{label} [{current ?? "not set"}] ('-' clears)",
            v =>
            {
                if (string.IsNullOrWhiteSpace(v))
                    return current;

                if (v.Trim() == "-")
                    return null;

                return validate(v);
            });

    // Edits an optional date.
    public static DateOnly? OptionalDate(
        string label,
        DateOnly? current,
        Func<DateOnly, DateOnly> validate) =>
        AskValue<DateOnly?>(
            $"{label} ({Guard.DateFormat}) " +
            $"[{current?.ToString(Guard.DateFormat) ?? "not set"}] " +
            "('-' clears)",
            v =>
            {
                if (string.IsNullOrWhiteSpace(v))
                    return current;

                if (v.Trim() == "-")
                    return null;

                return validate(Guard.ParseDate(v, label));
            });

    // Edits the optional gender field.
    public static Gender? OptionalGender(Gender? current) =>
        AskValue<Gender?>(
            $"Sex (Male/Female/Other) " +
            $"[{current?.ToString() ?? "not set"}] ('-' clears)",
            v =>
            {
                if (string.IsNullOrWhiteSpace(v))
                    return current;

                if (v.Trim() == "-")
                    return null;

                if (Enum.TryParse(
                        v.Trim(),
                        ignoreCase: true,
                        out Gender result) &&
                    Enum.IsDefined(result))
                    return result;

                throw new LibraryException(
                    "Enter Male, Female, or Other.");
            });

    // Edits the preferred language.
    public static string Language(string current) =>
        Optional(
            $"Language ({string.Join("/", Guard.Languages)})",
            current,
            Guard.Language);

    // Reads a valid publication year.
    public static int Year(int? current = null)
    {
        string label = current is null
            ? "Publication year"
            : $"Publication year [{current}]";

        string result = Ask(label, v =>
        {
            if (current is not null &&
                string.IsNullOrWhiteSpace(v))
                return current.Value.ToString();

            if (!int.TryParse(v.Trim(), out int year))
                throw new LibraryException(
                    "Enter the year as a whole number.");

            return Guard.Year(year).ToString();
        });

        return int.Parse(result);
    }

    // Reads a password using line-based input.
    public static string Password(string label)
    {
        Console.Write($"{label}: ");
        return ReadLine();
    }

    // Reads and confirms a new password.
    public static string NewPassword()
    {
        while (true)
        {
            try
            {
                string first = Guard.Password(
                    Password("New password (8+ characters, letters and digits)"));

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

    // Asks a yes-or-no question.
    public static bool Confirm(string question)
    {
        Console.Write($"{question} (y/N): ");

        return ReadLine().Trim().Equals(
            "y", StringComparison.OrdinalIgnoreCase);
    }

    // Waits for Enter.
    public static void Pause()
    {
        Console.Write("\nPress Enter to continue...");
        ReadLine();
    }
}
