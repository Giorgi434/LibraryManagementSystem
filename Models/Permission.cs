namespace LibraryManagementSystem.Models;

// Lists the actions that a role can be allowed to perform.
[Flags]
public enum Permission
{
    None = 0,
    ViewBooks = 1,
    BorrowBooks = 2,
    ReturnBooks = 4,
    ManageBooks = 8,
    ViewAllRecords = 16
}