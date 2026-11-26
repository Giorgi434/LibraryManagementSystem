using System.Text.Json.Serialization;

namespace LibraryManagementSystem.Models;

// Stores the personal details that belong to an account.
public class Profile
{
    // The person's full name.
    public string FullName { get; }

    // The person's unique email address.
    public string Email { get; }

    // The person's contact phone number.
    public string Phone { get; }

    // Creates a profile and validates every field.
    [JsonConstructor]
    public Profile(string fullName, string email, string phone)
    {
        FullName = Guard.Text(fullName, "Full name", 100);
        Email = Guard.Email(email);
        Phone = Guard.Phone(phone);
    }
}