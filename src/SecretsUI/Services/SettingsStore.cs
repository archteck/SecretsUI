using System.Text.Json;
using System.Text.Json.Serialization;

namespace SecretsUI.Services;

/// <summary>What the app remembers between runs. Never holds a secret value.</summary>
public sealed class AppSettings
{
    /// <summary>Folder scanned for projects (e.g. the folder holding all your repos).</summary>
    public string? ProjectRoot { get; set; }

    /// <summary>UserSecretsId of the store that was open last.</summary>
    public string? LastSecretsId { get; set; }

    /// <summary>List projects that have no UserSecretsId too.</summary>
    public bool ShowAllProjects { get; set; }

    /// <summary>Hide the secret stores that no project in the scanned folder uses.</summary>
    public bool HideOtherStores { get; set; }
}

[JsonSerializable(typeof(AppSettings))]
[JsonSourceGenerationOptions(WriteIndented = true)]
internal sealed partial class SettingsJsonContext : JsonSerializerContext;

/// <summary>Small JSON settings file in the user's app data folder.</summary>
public sealed class SettingsStore(string? filePath = null)
{
    private readonly string _filePath = filePath ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SecretsUI", "settings.json");

    public AppSettings Load()
    {
        try
        {
            return File.Exists(_filePath)
                ? JsonSerializer.Deserialize(File.ReadAllText(_filePath), SettingsJsonContext.Default.AppSettings) ?? new AppSettings()
                : new AppSettings();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return new AppSettings();
        }
    }

    public void Save(AppSettings settings)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            File.WriteAllText(_filePath, JsonSerializer.Serialize(settings, SettingsJsonContext.Default.AppSettings));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Settings are a convenience: never fail the app over them.
        }
    }
}
