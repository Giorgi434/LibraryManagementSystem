using System.Text.Json.Serialization;

namespace LibraryManagementSystem.Models;

// A regular library member who can view, borrow, and return books.
public class User : Account
{
    // Identifies this account as a regular user.
    [JsonIgnore]
    public override UserRole Role => UserRole.User;

    // Grants only viewing, borrowing, and returning.
    [JsonIgnore]
    public override Permission Permissions =>
        Permission.ViewBooks | Permission.BorrowBooks | Permission.ReturnBooks;

    // Creates a regular user account.
    [JsonConstructor]
    public User(string id, string username, string passwordHash,
                string passwordSalt, DateTime createdAt, Profile profile)
        : base(id, username, passwordHash, passwordSalt, createdAt, profile) { }
}