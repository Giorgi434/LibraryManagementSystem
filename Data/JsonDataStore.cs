using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using System.Text.Json;

namespace LibraryManagementSystem.Data;

// Saves and loads library data as a readable JSON file.
public class JsonDataStore : IDataStore
{
    // The location of the data file.
    private readonly string _filePath;

    // Formats the JSON so it is easy to read.
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    // Creates a store for the given file path.
    public JsonDataStore(string filePath) => _filePath = Path.GetFullPath(filePath);

    // Reads the data file, or returns null on the first run.
    public LibraryData? Load()
    {
        try
        {
            if (!File.Exists(_filePath))
                return null;

            return JsonSerializer.Deserialize<LibraryData>(File.ReadAllText(_filePath), _options)
                   ?? throw new LibraryException("The data file is empty or invalid.");
        }
        catch (Exception ex)
        {
            // Stop here so a damaged file is never silently overwritten.
            throw new LibraryException($"Could not load '{_filePath}': {ex.Message}", ex);
        }
    }

    // Writes to a temporary file first, then replaces the real file.
    public void Save(LibraryData data)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

            string tempPath = _filePath + ".tmp";
            File.WriteAllText(tempPath, JsonSerializer.Serialize(data, _options));
            File.Move(tempPath, _filePath, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new LibraryException($"Could not save the data: {ex.Message}", ex);
        }
    }
}