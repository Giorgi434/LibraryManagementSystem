using LibraryManagementSystem.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

// Handles registration, login, profiles, and passwords.
public class AuthService : ServiceBase, IAuthService
{
    private const string LoginError = "Invalid login details.";

    private readonly IPasswordHasher _hasher;

    public AuthService(
        LibraryContext context,
        IPasswordHasher hasher) : base(context)
    {
        _hasher = hasher;
    }

    // Registers a new user and saves the data asynchronously.
    public async Task<User> RegisterAsync(
        string username,
        string password,
        Profile profile,
        CancellationToken cancellationToken = default)
    {
        string name = Guard.Username(username);
        Guard.Password(password);

        if (profile is null)
            throw new LibraryException("A profile is required to register.");

        BlacklistEntry? match = Context.Data.BlacklistEntries
            .FirstOrDefault(entry => MatchesBlacklist(profile, entry));

        if (match is not null)
        {
            throw new LibraryException(
                $"Registration blocked. You are blacklisted for: " +
                $"{match.Reason}. {match.Details}");
        }

        if (AllAccounts().Any(a => Same(a.Username, name)))
            throw new LibraryException("That username is already taken.");

        EnsureEmailIsFree(profile.Email, null);

        var (hash, salt) = _hasher.Hash(password);

        string id = IdGenerator.Next(
            Context.Data,
            IdGenerator.User);

        User user = new(
            id,
            name,
            hash,
            salt,
            DateTime.UtcNow,
            profile);

        Context.Data.Users.Add(user);

        await Context.SaveOrRollbackAsync(
            () => Context.Data.Users.Remove(user),
            cancellationToken);

        return user;
    }

    // Logs in a regular user.
    public User LoginUser(string usernameOrId, string password)
    {
        string key = (usernameOrId ?? string.Empty).Trim();

        User? user = Context.Data.Users.FirstOrDefault(
            u => Same(u.Id, key) || Same(u.Username, key));

        return user is not null && PasswordMatches(user, password)
            ? user
            : throw new LibraryException(LoginError);
    }

    // Logs in an administrator.
    public Administrator LoginAdministrator(
        string adminId,
        string password)
    {
        string key = (adminId ?? string.Empty).Trim();

        Administrator? admin = Context.Data.Administrators
            .FirstOrDefault(a => Same(a.Id, key));

        return admin is not null && PasswordMatches(admin, password)
            ? admin
            : throw new LibraryException(LoginError);
    }

    // Updates a profile and saves the changes asynchronously.
    public async Task UpdateProfileAsync(
        Account account,
        Profile profile,
        CancellationToken cancellationToken = default)
    {
        RequireRegistered(account);

        if (profile is null)
            throw new LibraryException("Profile is required.");

        EnsureEmailIsFree(profile.Email, account);

        Profile current = account.Profile;

        if (account.Role != UserRole.Administrator &&
            (profile.Position != current.Position ||
             profile.Department != current.Department ||
             profile.WorkingSince != current.WorkingSince))
        {
            throw new LibraryException(
                "Only administrators can change work details.");
        }

        Profile old = account.Profile;
        account.UpdateProfile(profile);

        await Context.SaveOrRollbackAsync(
            () => account.UpdateProfile(old),
            cancellationToken);
    }

    // Changes a password and saves it asynchronously.
    public async Task ChangePasswordAsync(
        Account account,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        RequireRegistered(account);

        if (!PasswordMatches(account, currentPassword))
            throw new LibraryException(
                "The current password is incorrect.");

        Guard.Password(newPassword);

        if (newPassword == currentPassword)
            throw new LibraryException(
                "The new password must be different.");

        string oldHash = account.PasswordHash;
        string oldSalt = account.PasswordSalt;

        var (hash, salt) = _hasher.Hash(newPassword);

        account.SetCredentials(hash, salt);

        await Context.SaveOrRollbackAsync(
            () => account.SetCredentials(oldHash, oldSalt),
            cancellationToken);
    }

    // Returns all registered users.
    public IReadOnlyList<User> GetUsers(Account actor)
    {
        Authorize(actor, Permission.ViewAllRecords);

        return Context.Data.Users
            .OrderBy(u => u.Id.Length)
            .ThenBy(u => u.Id)
            .ToList();
    }

    // Finds a user by ID or username.
    public User GetUser(Account actor, string userIdOrUsername)
    {
        Authorize(actor, Permission.ViewAllRecords);

        string key = (userIdOrUsername ?? string.Empty).Trim();

        return Context.Data.Users.FirstOrDefault(
            u => Same(u.Id, key) || Same(u.Username, key))
            ?? throw new LibraryException(
                $"No user was found with ID or username '{key}'.");
    }

    // Returns all user and administrator accounts.
    private IEnumerable<Account> AllAccounts() =>
        Context.Data.Users.Cast<Account>()
            .Concat(Context.Data.Administrators);

    // Checks whether an email address is already in use.
    private void EnsureEmailIsFree(string email, Account? owner)
    {
        if (AllAccounts().Any(a =>
            !ReferenceEquals(a, owner) &&
            Same(a.Profile.Email, email)))
        {
            throw new LibraryException(
                "That email address is already in use.");
        }
    }

    // Compares email, phone, or the complete first-and-last-name pair.
    private static bool MatchesBlacklist(
        Profile profile,
        BlacklistEntry entry)
    {
        bool emailMatch = Same(profile.Email, entry.Email);

        string phoneA = new(
            profile.Phone.Where(char.IsDigit).ToArray());

        string phoneB = new(
            entry.Phone.Where(char.IsDigit).ToArray());

        bool phoneMatch =
            phoneA.Length > 0 && phoneA == phoneB;

        bool nameMatch =
            Same(profile.FirstName, entry.FirstName) &&
            Same(profile.LastName, entry.LastName);

        return emailMatch || phoneMatch || nameMatch;
    }

    // Verifies the supplied password.
    private bool PasswordMatches(
        Account account,
        string password) =>
        _hasher.Verify(
            password ?? string.Empty,
            account.PasswordHash,
            account.PasswordSalt);

    // Compares strings without case sensitivity.
    private static bool Same(string a, string b) =>
        string.Equals(
            a,
            b,
            StringComparison.OrdinalIgnoreCase);
}