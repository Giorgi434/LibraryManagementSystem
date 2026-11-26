using System.Text.Json.Serialization;

namespace LibraryManagementSystem.Models;

// Base class for the data and behavior shared by all accounts.
public abstract class Account
{
    // The unique account ID.
    public string Id { get; }

    // The unique login name.
    public string Username { get; }

    // The salted hash of the password (the password itself is never stored).
    public string PasswordHash { get; private set; }

    // The random salt used to create the password hash.
    public string PasswordSalt { get; private set; }

    // The date and time when the account was created.
    public DateTime CreatedAt { get; }

    // The personal profile of the account owner.
    public Profile Profile { get; private set; }

    // The role, defined by each derived class.
    [JsonIgnore]
    public abstract UserRole Role { get; }

    // The allowed actions, defined by each derived class.
    [JsonIgnore]
    public abstract Permission Permissions { get; }

    // Initializes the shared account data.
    protected Account(string id, string username, string passwordHash,
                      string passwordSalt, DateTime createdAt, Profile profile)
    {
        Id = Guard.Text(id, "Account ID", 20);
        Username = Guard.Username(username);
        PasswordHash = Guard.Text(passwordHash, "Password hash", 200);
        PasswordSalt = Guard.Text(passwordSalt, "Password salt", 200);
        CreatedAt = createdAt;
        Profile = profile ?? throw new LibraryException("Every account needs a profile.");
    }

    // Reports whether this account has a specific permission.
    public bool Can(Permission permission) => (Permissions & permission) == permission;

    // Replaces the profile with a new validated one.
    public void UpdateProfile(Profile profile) =>
        Profile = profile ?? throw new LibraryException("Profile is required.");

    // Replaces the stored password credentials.
    public void SetCredentials(string hash, string salt)
    {
        PasswordHash = Guard.Text(hash, "Password hash", 200);
        PasswordSalt = Guard.Text(salt, "Password salt", 200);
    }
}