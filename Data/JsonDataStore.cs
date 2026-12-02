using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace LibraryManagementSystem.Data;

// Saves and loads library data asynchronously in JSON format.
public class JsonDataStore : IDataStore
{
    // Stores the JSON file path.
    private readonly string _filePath;

    // Formats JSON with indentation.
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    // Initializes the data store.
    public JsonDataStore(string filePath)
    {
        _filePath = Path.GetFullPath(filePath);
    }

    // Loads library data asynchronously.
    public async Task<LibraryData?> LoadAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!File.Exists(_filePath))
                return null;

            string json = await File.ReadAllTextAsync(
                _filePath,
                cancellationToken);

            json = MigrateLegacyProfiles(json);

            return JsonSerializer.Deserialize<LibraryData>(
                json,
                _options)
                ?? throw new LibraryException(
                    "The data file is empty or invalid.");
        }
        catch (Exception ex) when (
            ex is not OperationCanceledException)
        {
            throw new LibraryException(
                $"Could not load '{_filePath}': {ex.Message}",
                ex);
        }
    }

    // Converts old FullName fields into FirstName and LastName.
    private static string MigrateLegacyProfiles(string json)
    {
        if (JsonNode.Parse(json) is not JsonObject root)
            return json;

        foreach (string section in new[] { "Users", "Administrators" })
        {
            if (root[section] is not JsonArray accounts)
                continue;

            foreach (JsonNode? account in accounts)
            {
                if (account?["Profile"] is not JsonObject profile ||
                    profile.ContainsKey("FirstName") ||
                    !profile.ContainsKey("FullName"))
                    continue;

                string fullName =
                    profile["FullName"]?.GetValue<string>()
                    ?? string.Empty;

                string[] parts = fullName.Split(
                    ' ',
                    2,
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries);

                string first = parts.Length > 0
                    ? parts[0]
                    : "Unknown";

                profile["FirstName"] = first;
                profile["LastName"] =
                    parts.Length > 1 ? parts[1] : first;

                profile.Remove("FullName");
            }
        }

        return root.ToJsonString();
    }

    // Saves library data asynchronously using a temporary file.
    public async Task SaveAsync(
        LibraryData data,
        CancellationToken cancellationToken = default)
    {
        string tempPath = _filePath + ".tmp";

        try
        {
            Directory.CreateDirectory(
                Path.GetDirectoryName(_filePath)!);

            string json = JsonSerializer.Serialize(
                data,
                _options);

            await File.WriteAllTextAsync(
                tempPath,
                json,
                cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            File.Move(
                tempPath,
                _filePath,
                overwrite: true);
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException)
        {
            throw new LibraryException(
                $"Could not save the data: {ex.Message}",
                ex);
        }
        finally
        {
            // Removes an unfinished temporary file.
            if (File.Exists(tempPath))
            {
                try
                {
                    File.Delete(tempPath);
                }
                catch
                {
                    // Cleanup errors do not replace the original error.
                }
            }
        }
    }
}