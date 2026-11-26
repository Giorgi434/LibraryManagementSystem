using LibraryManagementSystem.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

// Handles registration, login, profiles, and passwords.
public class AuthService : ServiceBase, IAuthService
{
    // One message for all failed logins, so account details are not revealed.
    private const string LoginError = "Invalid login details.";

    // The tool used to protect passwords.
    private readonly IPasswordHasher _hasher;

    // Creates the authentication service.
    public AuthService(LibraryContext context, IPasswordHasher hasher) : base(context) => _hasher = hasher;

    // Validates the details, then creates and saves a new user.
    public User Register(string username, string password, Profile profile)
    {
        string name = Guard.Username(username);
        Guard.Password(password);

        if (profile is null)
            throw new LibraryException("A profile is required to register.");

        // Usernames and emails must be unique across all account types.
        if (AllAccounts().Any(a => Same(a.Username, name)))
            throw new LibraryException("That username is already taken.");
        EnsureEmailIsFree(profile.Email, null);

        var (hash, salt) = _hasher.Hash(password);
        string id = IdGenerator.Next(Context.Data, IdGenerator.User);
        User user = new(id, name, hash, salt, DateTime.UtcNow, profile);

        Context.Data.Users.Add(user);
        Context.SaveOrRollback(() => Context.Data.Users.Remove(user));
        return user;
    }

    // Finds a user by username or ID and checks the password.
    public User LoginUser(string usernameOrId, string password)
    {
        string key = (usernameOrId ?? string.Empty).Trim();
        User? user = Context.Data.Users.FirstOrDefault(u => Same(u.Id, key) || Same(u.Username, key));

        return user is not null && PasswordMatches(user, password)
            ? user
            : throw new LibraryException(LoginError);
    }

    // Finds an administrator by unique ID and checks the password.
    public Administrator LoginAdministrator(string adminId, string password)
    {
        string key = (adminId ?? string.Empty).Trim();
        Administrator? admin = Context.Data.Administrators.FirstOrDefault(a => Same(a.Id, key));

        return admin is not null && PasswordMatches(admin, password)
            ? admin
            : throw new LibraryException(LoginError);
    }

    // Saves a new profile after checking that the email is unique.
    public void UpdateProfile(Account account, Profile profile)
    {
        RequireRegistered(account);

        if (profile is null)
            throw new LibraryException("Profile is required.");
        EnsureEmailIsFree(profile.Email, account);

        Profile old = account.Profile;
        account.UpdateProfile(profile);
        Context.SaveOrRollback(() => account.UpdateProfile(old));
    }

    // Verifies the current password before saving a new one.
    public void ChangePassword(Account account, string currentPassword, string newPassword)
    {
        RequireRegistered(account);

        if (!PasswordMatches(account, currentPassword))
            throw new LibraryException("The current password is incorrect.");
        Guard.Password(newPassword);
        if (newPassword == currentPassword)
            throw new LibraryException("The new password must be different.");

        string oldHash = account.PasswordHash;
        string oldSalt = account.PasswordSalt;
        var (hash, salt) = _hasher.Hash(newPassword);

        account.SetCredentials(hash, salt);
        Context.SaveOrRollback(() => account.SetCredentials(oldHash, oldSalt));
    }

    // Lists all users for an administrator.
    public IReadOnlyList<User> GetUsers(Account actor)
    {
        Authorize(actor, Permission.ViewAllRecords);
        return Context.Data.Users.OrderBy(u => u.Id.Length).ThenBy(u => u.Id).ToList();
    }

    // Combines users and administrators into one sequence.
    private IEnumerable<Account> AllAccounts() =>
        Context.Data.Users.Cast<Account>().Concat(Context.Data.Administrators);

    // Rejects an email that belongs to a different account.
    private void EnsureEmailIsFree(string email, Account? owner)
    {
        if (AllAccounts().Any(a => !ReferenceEquals(a, owner) && Same(a.Profile.Email, email)))
            throw new LibraryException("That email address is already in use.");
    }

    // Checks a password against an account's saved credentials.
    private bool PasswordMatches(Account account, string password) =>
        _hasher.Verify(password ?? string.Empty, account.PasswordHash, account.PasswordSalt);

    // Compares two texts while ignoring letter case.
    private static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
}