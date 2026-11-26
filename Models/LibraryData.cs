namespace LibraryManagementSystem.Models;

// The root object that is saved to and loaded from storage.
public class LibraryData
{
    // All books in the collection.
    public List<Book> Books { get; set; } = new();

    // All regular user accounts.
    public List<User> Users { get; set; } = new();

    // All administrator accounts.
    public List<Administrator> Administrators { get; set; } = new();

    // All borrowing records, both active and returned.
    public List<BorrowRecord> BorrowRecords { get; set; } = new();

    // The last number issued for each ID prefix, so IDs are never reused.
    public Dictionary<string, int> IdCounters { get; set; } = new();
}