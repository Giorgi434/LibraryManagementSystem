namespace LibraryManagementSystem.Models;

// Represents a broken library rule or invalid input, with a user-friendly message.
public class LibraryException : Exception
{
    // Creates an error with a message that can be shown on screen.
    public LibraryException(string message) : base(message) { }

    // Creates an error that also keeps the original technical cause.
    public LibraryException(string message, Exception inner) : base(message, inner) { }
}