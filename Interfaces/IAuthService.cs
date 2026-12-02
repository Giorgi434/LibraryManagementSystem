using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces;

// Defines authentication and account management operations.
public interface IAuthService
{
    Task<User> RegisterAsync(
        string username,
        string password,
        Profile profile,
        CancellationToken cancellationToken = default);

    User LoginUser(string usernameOrId, string password);

    Administrator LoginAdministrator(string adminId, string password);

    Task UpdateProfileAsync(
        Account account,
        Profile profile,
        CancellationToken cancellationToken = default);

    Task ChangePasswordAsync(
        Account account,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default);

    IReadOnlyList<User> GetUsers(Account actor);

    User GetUser(Account actor, string userIdOrUsername);
}