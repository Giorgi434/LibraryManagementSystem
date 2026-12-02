using System.Text.Json.Serialization;

namespace LibraryManagementSystem.Models;

// The sex shown in a profile; it is saved in the data file as readable text.
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Gender
{
    Male,
    Female,
    Other
}