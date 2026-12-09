using System.IO;
using System.Text.Json;
using Microsoft.Win32;

namespace TranslucentTaskbar;

public sealed class Settings
{
    public string Mode { get; set; } = "Blur";
    public string Tint { get; set; } = "Dark";
    public byte Alpha { get; set; } = 102;
    public bool Autostart { get; set; }

    private static string FilePath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TranslucentTaskbar", "settings.json");

    public static Settings Load()
    {
        try
        {
            return JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new Settings();
        }
        catch
        {
            return new Settings();
        }
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this));
    }

    public Mode? ToMode() => Mode switch
    {
        "Blur" => new Mode(AccentState.ACCENT_ENABLE_BLURBEHIND, Color()),
        "Acrylic" => new Mode(AccentState.ACCENT_ENABLE_ACRYLICBLURBEHIND, Color()),
        "Clear" => new Mode(AccentState.ACCENT_ENABLE_TRANSPARENTGRADIENT, Color()),
        _ => null,
    };

    public uint Color() =>
        Tint == "None" ? 0u : ((uint)Alpha << 24) | Presets.Tints[Tint];
}

public static class Presets
{
    public static readonly Dictionary<string, uint> Tints = new()
    {
        ["Dark"] = 0x202020u,
        ["Blue"] = 0x2B3A52u,
        ["Magenta"] = 0x2D2038u,
        ["None"] = 0x000000u,
    };
}

public static class Autostart
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "TranslucentTaskbar";

    public static bool IsEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey);
        return key?.GetValue(ValueName) is string;
    }

    public static void Set(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        if (enabled) key.SetValue(ValueName, $"\"{Environment.ProcessPath}\"");
        else key.DeleteValue(ValueName, throwOnMissingValue: false);
    }
}
