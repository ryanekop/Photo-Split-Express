using System;
using System.IO;
using System.Text.Json;

namespace PhotoSplitExpress.Services;

public static class SettingsService
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "PhotoSplitExpress",
        "settings.json"
    );

    private static AppPreferences _preferences = new();

    static SettingsService()
    {
        Load();
    }

    public static string Language
    {
        get => _preferences.Language;
        set
        {
            _preferences.Language = value;
            Save();
        }
    }

    public static bool IncludeJpeg
    {
        get => _preferences.IncludeJpeg;
        set
        {
            _preferences.IncludeJpeg = value;
            Save();
        }
    }

    public static bool IncludeRaw
    {
        get => _preferences.IncludeRaw;
        set
        {
            _preferences.IncludeRaw = value;
            Save();
        }
    }

    public static bool ProcessSubfolders
    {
        get => _preferences.ProcessSubfolders;
        set
        {
            _preferences.ProcessSubfolders = value;
            Save();
        }
    }

    private static void Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                _preferences = JsonSerializer.Deserialize<AppPreferences>(json) ?? new AppPreferences();
            }
        }
        catch
        {
            _preferences = new AppPreferences();
        }
    }

    private static void Save()
    {
        try
        {
            var dir = Path.GetDirectoryName(SettingsPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            
            var json = JsonSerializer.Serialize(_preferences, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsPath, json);
        }
        catch { }
    }
}

public class AppPreferences
{
    public string Language { get; set; } = "id-ID";
    public bool IncludeJpeg { get; set; } = true;
    public bool IncludeRaw { get; set; } = true;
    public bool ProcessSubfolders { get; set; } = true;
}
