
using System.Text.Json.Serialization;

namespace LibraryManagementSystem.Models;

// Stores the personal details that belong to an account.
public class Profile
{
    // The person's first name.
    public string FirstName { get; }

    // The person's last name (surname).
    public string LastName { get; }

    // The person's patronymic (optional).
    public string? Patronymic { get; }

    // The person's unique email address.
    public string Email { get; }

    // The person's contact phone number.
    public string Phone { get; }

    // The date of birth (optional).
    public DateOnly? BirthDate { get; }

    // The person's sex (optional).
    public Gender? Gender { get; }

    // Returns a default avatar based on the selected gender.
    [JsonIgnore]
    public string DefaultAvatar => Gender switch
    {
        global::LibraryManagementSystem.Models.Gender.Male => "👨",
        global::LibraryManagementSystem.Models.Gender.Female => "👩",
        _ => "🧑"
    };

    // The job position (optional, managed by administrators).
    public string? Position { get; }

    // The department (optional, managed by administrators).
    public string? Department { get; }

    // The date when the person started working (optional, managed by administrators).
    public DateOnly? WorkingSince { get; }

    // The city or address (optional).
    public string? Location { get; }

    // A short free-text description (optional).
    public string? Description { get; }

    // The preferred language.
    public string Language { get; }

    // The first and last name together, for headings and lists.
    [JsonIgnore]
    public string FullName => $"{FirstName} {LastName}";

    // The age in whole years, calculated from the birth date.
    [JsonIgnore]
    public int? Age
    {
        get
        {
            if (BirthDate is null)
                return null;

            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            int age = today.Year - BirthDate.Value.Year;

            if (BirthDate.Value.AddYears(age) > today)
                age--;

            return age;
        }
    }

    // Creates a profile and validates every field.
    // Optional values may be missing, so older saved data still loads.
    [JsonConstructor]
    public Profile(
        string firstName,
        string lastName,
        string email,
        string phone,
        string? patronymic = null,
        DateOnly? birthDate = null,
        Gender? gender = null,
        string? position = null,
        string? department = null,
        DateOnly? workingSince = null,
        string? location = null,
        string? description = null,
        string language = Guard.DefaultLanguage)
    {
        FirstName = Guard.PersonName(firstName, "First name");
        LastName = Guard.PersonName(lastName, "Last name");
        Patronymic = Guard.OptionalPersonName(patronymic, "Patronymic");
        Email = Guard.Email(email);
        Phone = Guard.Phone(phone);
        BirthDate = birthDate.HasValue
            ? Guard.BirthDate(birthDate.Value)
            : null;

        Gender = gender;

        Position = Guard.OptionalText(position, "Position", 60);
        Department = Guard.OptionalText(department, "Department", 60);

        WorkingSince = workingSince.HasValue
            ? Guard.WorkingSince(workingSince.Value, BirthDate)
            : null;

        Location = Guard.OptionalText(location, "Location", 100);
        Description = Guard.OptionalText(description, "Description", 300);
        Language = Guard.Language(language);
    }
}
