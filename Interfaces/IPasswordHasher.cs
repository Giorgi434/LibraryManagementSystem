namespace LibraryManagementSystem.Interfaces;

// Defines how passwords are protected and checked.
public interface IPasswordHasher
{
    // Creates a new salted hash for a password.
    (string Hash, string Salt) Hash(string password);

    // Checks a password against a stored hash and salt.
    bool Verify(string password, string hash, string salt);
}