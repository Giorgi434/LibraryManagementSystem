using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces;

// Defines registration, login, and account management.
public interface IAuthService
{
    // Registers a new regular user together with a profile.
    User Register(string username, string password, Profile profile);

    // Logs in a regular user by username or user ID.
    User LoginUser(string usernameOrId, string password);

    // Logs in an administrator by administrator ID.
    Administrator LoginAdministrator(string adminId, string password);

    // Updates the profile of the signed-in account.
    void UpdateProfile(Account account, Profile profile);

    // Changes the password of the signed-in account.
    void ChangePassword(Account account, string currentPassword, string newPassword);

    // Returns all regular users (administrators only).
    IReadOnlyList<User> GetUsers(Account actor);
}