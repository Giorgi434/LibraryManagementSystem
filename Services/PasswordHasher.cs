using LibraryManagementSystem.Interfaces;
using System.Security.Cryptography;

namespace LibraryManagementSystem.Services;

// Protects passwords using PBKDF2 with a random salt.
public class PasswordHasher : IPasswordHasher
{
    // Settings for the salt size, hash size, and hashing work.
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100_000;

    // Creates a new salt and hashes the password with it.
    public (string Hash, string Salt) Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        return (Convert.ToBase64String(Derive(password, salt)), Convert.ToBase64String(salt));
    }

    // Hashes the entered password and compares it securely.
    public bool Verify(string password, string hash, string salt)
    {
        byte[] actual = Derive(password, Convert.FromBase64String(salt));
        return CryptographicOperations.FixedTimeEquals(actual, Convert.FromBase64String(hash));
    }

    // Performs the PBKDF2 calculation.
    private static byte[] Derive(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
}