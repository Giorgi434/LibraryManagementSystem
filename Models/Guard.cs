using System.Text.RegularExpressions;

namespace LibraryManagementSystem.Models;

// Holds the shared validation rules used by the models and services.
public static class Guard
{
    // Checks that text is present, within the length limit, and free of control characters.
    public static string Text(string? value, string fieldName, int maxLength = 150)
    {
        string text = (value ?? string.Empty).Trim();

        if (text.Length == 0)
            throw new LibraryException($"{fieldName} cannot be empty.");
        if (text.Length > maxLength)
            throw new LibraryException($"{fieldName} cannot exceed {maxLength} characters.");
        if (text.Any(char.IsControl))
            throw new LibraryException($"{fieldName} contains invalid characters.");

        return text;
    }

    // Checks that a publication year is positive and not in the future.
    public static int Year(int year)
    {
        if (year < 1 || year > DateTime.Now.Year)
            throw new LibraryException($"Publication year must be between 1 and {DateTime.Now.Year}.");

        return year;
    }

    // Checks that a username uses 3-20 English letters, digits, or underscores.
    public static string Username(string? value)
    {
        string username = Text(value, "Username", 20);

        if (!Regex.IsMatch(username, @"\A[A-Za-z0-9_]{3,20}\z"))
            throw new LibraryException("Username must be 3-20 letters, digits, or underscores.");

        return username;
    }

    // Checks that an email address has a basic valid shape.
    public static string Email(string? value)
    {
        string email = Text(value, "Email", 100);

        if (!Regex.IsMatch(email, @"\A[^@\s]+@[^@\s]+\.[^@\s]+\z"))
            throw new LibraryException("Enter a valid email address, such as name@example.com.");

        return email;
    }

    // Checks that a phone number contains 7-15 digits and only common separators.
    public static string Phone(string? value)
    {
        string phone = Text(value, "Phone number", 25);
        int digits = phone.Count(char.IsAsciiDigit);

        if (!Regex.IsMatch(phone, @"\A\+?[0-9 ()\-]+\z") || digits < 7 || digits > 15)
            throw new LibraryException("Phone number must contain 7-15 digits (+, spaces, ( ) and - are allowed).");

        return phone;
    }

    // Checks that a password is long enough and mixes letters with digits.
    public static string Password(string? value)
    {
        string password = value ?? string.Empty;

        if (password.Length < 8 || password.Length > 64 ||
            !password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            throw new LibraryException("Password must be 8-64 characters with at least one letter and one digit.");

        return password;
    }
}