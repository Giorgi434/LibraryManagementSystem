
using System.Globalization;
using System.Text.RegularExpressions;

namespace LibraryManagementSystem.Models;

public static class Guard
{
    public const string DefaultLanguage = "English";

    public static readonly IReadOnlyList<string> Languages =
        new[] { "English", "Georgian", "Russian", "German" };

    public const string DateFormat = "yyyy-MM-dd";

    public static string Text(
        string? value,
        string fieldName,
        int maxLength = 150)
    {
        string text = (value ?? string.Empty).Trim();

        if (text.Length == 0)
            throw new LibraryException(
                $"{fieldName} cannot be empty.");

        if (text.Length > maxLength)
            throw new LibraryException(
                $"{fieldName} cannot exceed {maxLength} characters.");

        if (text.Any(char.IsControl))
            throw new LibraryException(
                $"{fieldName} contains invalid characters.");

        return text;
    }

    public static int Year(int year)
    {
        if (year < 1 || year > DateTime.Now.Year)
            throw new LibraryException(
                $"Publication year must be between 1 and {DateTime.Now.Year}.");

        return year;
    }

    public static string Username(string? value)
    {
        string username = Text(value, "Username", 20);

        if (!Regex.IsMatch(username, @"\A[A-Za-z0-9_]{3,20}\z"))
            throw new LibraryException(
                "Username must be 3-20 letters, digits, or underscores.");

        return username;
    }

    public static string Email(string? value)
    {
        string email = Text(value, "Email", 100);

        if (!Regex.IsMatch(email, @"\A[^@\s]+@[^@\s]+\.[^@\s]+\z"))
            throw new LibraryException(
                "Enter a valid email address, such as name@example.com.");

        return email;
    }

    public static string Phone(string? value)
    {
        string phone = Text(value, "Phone number", 25);
        int digits = phone.Count(char.IsAsciiDigit);

        if (!Regex.IsMatch(phone, @"\A\+?[0-9 ()\-]+\z") ||
            digits < 7 || digits > 15)
        {
            throw new LibraryException(
                "Phone number must contain 7-15 digits.");
        }

        return phone;
    }

    public static string Password(string? value)
    {
        string password = value ?? string.Empty;

        if (password.Length < 8 || password.Length > 64 ||
            !password.Any(char.IsLetter) ||
            !password.Any(char.IsDigit))
        {
            throw new LibraryException(
                "Password must be 8-64 characters with at least one letter and one digit.");
        }

        return password;
    }

    public static string? OptionalText(
        string? value,
        string fieldName,
        int maxLength = 150) =>
        string.IsNullOrWhiteSpace(value)
            ? null
            : Text(value, fieldName, maxLength);

    public static string PersonName(
        string? value,
        string fieldName)
    {
        string name = Text(value, fieldName, 60);

        if (!name.Any(char.IsLetter))
            throw new LibraryException(
                $"{fieldName} must contain letters.");

        return name;
    }

    public static string? OptionalPersonName(
        string? value,
        string fieldName) =>
        string.IsNullOrWhiteSpace(value)
            ? null
            : PersonName(value, fieldName);

    // Accepts dates such as 2003-3-4 and 2003-03-04.
    public static DateOnly ParseDate(
        string? value,
        string fieldName)
    {
        string text = Text(value, fieldName, 30);

        string[] formats =
        {
            "yyyy-M-d",
            "yyyy-MM-dd",
            "yyyy-M-dd",
            "yyyy-MM-d"
        };

        if (!DateOnly.TryParseExact(
                text,
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateOnly date))
        {
            throw new LibraryException(
                $"{fieldName} must be a real date written as YYYY-M-D.");
        }

        return date;
    }

    public static DateOnly BirthDate(DateOnly date)
    {
        if (date > DateOnly.FromDateTime(DateTime.Today))
            throw new LibraryException(
                "Birth date cannot be in the future.");

        if (date.Year < 1900)
            throw new LibraryException(
                "Birth date cannot be before 1900.");

        return date;
    }

    public static DateOnly WorkingSince(
        DateOnly date,
        DateOnly? birthDate)
    {
        if (date > DateOnly.FromDateTime(DateTime.Today))
            throw new LibraryException(
                "Working-since date cannot be in the future.");

        if (birthDate is not null &&
            date < birthDate.Value)
            throw new LibraryException(
                "Working-since date cannot be before the birth date.");

        return date;
    }

    public static string Language(string? value)
    {
        string text = Text(value, "Language", 30);

        return Languages.FirstOrDefault(
            l => l.Equals(
                text,
                StringComparison.OrdinalIgnoreCase))
            ?? throw new LibraryException(
                $"Language must be one of: {string.Join(", ", Languages)}.");
    }
}
