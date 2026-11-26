using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces;

// Defines how library data is loaded and saved.
public interface IDataStore
{
    // Returns the saved data, or null when nothing has been saved yet.
    LibraryData? Load();

    // Saves all library data.
    void Save(LibraryData data);
}