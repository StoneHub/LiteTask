using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using LiteTask.Models;

namespace LiteTask.Services;

/// <summary>
/// Manages loading and saving application settings from JSON.
/// </summary>
public class SettingsService
{
    private const string SettingsFileName = "settings.json";
    private readonly string _settingsPath;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public SettingsService()
    {
        // Store settings in the same directory as the executable
        string exeDirectory = AppContext.BaseDirectory;
        _settingsPath = Path.Combine(exeDirectory, SettingsFileName);
    }

    /// <summary>
    /// Loads settings from JSON file, or creates default settings if file doesn't exist.
    /// </summary>
    public AppSettings LoadSettings()
    {
        try
        {
            if (File.Exists(_settingsPath))
            {
                string json = File.ReadAllText(_settingsPath);
                var settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                if (settings != null)
                {
                    return settings;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load settings: {ex.Message}");
        }

        // Return default settings and save them
        var defaultSettings = new AppSettings();
        SaveSettings(defaultSettings);
        return defaultSettings;
    }

    /// <summary>
    /// Saves current settings to JSON file.
    /// </summary>
    public void SaveSettings(AppSettings settings)
    {
        try
        {
            string json = JsonSerializer.Serialize(settings, JsonOptions);
            File.WriteAllText(_settingsPath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to save settings: {ex.Message}");
        }
    }

    /// <summary>
    /// Gets the full path to the settings file.
    /// </summary>
    public string GetSettingsPath() => _settingsPath;
}
