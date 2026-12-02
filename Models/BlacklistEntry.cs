
using System.Text.Json.Serialization;

namespace LibraryManagementSystem.Models;

// Stores the identity details and verified reason for a blacklist entry.
public class BlacklistEntry
{
    public string Id { get; }
    public string UserId { get; }
    public string FirstName { get; }
    public string LastName { get; }
    public string Email { get; }
    public string Phone { get; }
    public BlacklistReason Reason { get; }
    public string Details { get; }
    public DateTime AddedAt { get; }
    public string AdministratorId { get; }

    [JsonConstructor]
    public BlacklistEntry(
        string id,
        string userId,
        string firstName,
        string lastName,
        string email,
        string phone,
        BlacklistReason reason,
        string details,
        DateTime addedAt,
        string administratorId)
    {
        Id = Guard.Text(id, "Blacklist ID", 20);
        UserId = Guard.Text(userId, "User ID", 20);
        FirstName = Guard.PersonName(firstName, "First name");
        LastName = Guard.PersonName(lastName, "Last name");
        Email = Guard.Email(email);
        Phone = Guard.Phone(phone);
        Reason = reason;
        Details = Guard.Text(details, "Blacklist details", 300);
        AddedAt = addedAt;
        AdministratorId = Guard.Text(administratorId, "Administrator ID", 20);
    }
}
