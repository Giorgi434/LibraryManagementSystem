using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data;

// Creates sequential IDs that are never reused.
public static class IdGenerator
{
    // The prefixes for each kind of ID.
    public const string Book = "BK";
    public const string User = "USR";
    public const string Admin = "ADM";
    public const string Record = "LN";

    // Advances the saved counter and returns the next ID, such as BK-0001.
    public static string Next(LibraryData data, string prefix)
    {
        int next = data.IdCounters.GetValueOrDefault(prefix) + 1;
        data.IdCounters[prefix] = next;
        return $"{prefix}-{next:D4}";
    }
}