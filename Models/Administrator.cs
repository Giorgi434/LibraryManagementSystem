using System.Text.Json.Serialization;

namespace LibraryManagementSystem.Models;

// A staff account that manages the book collection and views records.
public class Administrator : Account
{
    // Identifies this account as an administrator.
    [JsonIgnore]
    public override UserRole Role => UserRole.Administrator;

    // Grants viewing, book management, and access to all records.
    [JsonIgnore]
    public override Permission Permissions =>
        Permission.ViewBooks | Permission.ManageBooks | Permission.ViewAllRecords;

    // Creates an administrator account.
    [JsonConstructor]
    public Administrator(string id, string username, string passwordHash,
                         string passwordSalt, DateTime createdAt, Profile profile)
        : base(id, username, passwordHash, passwordSalt, createdAt, profile) { }
}