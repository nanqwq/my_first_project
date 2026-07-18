using System.IO;
using System.Text.Json;
using BreathingRelax.Models;
using BreathingRelax.Services.Interfaces;

namespace BreathingRelax.Services;

/// <summary>
/// 设置持久化服务：JSON 读写到 %APPDATA%\BreathingRelax\settings.json
/// </summary>
public class SettingsService : ISettingsService
{
    private static readonly string SettingsDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "BreathingRelax");

    private static readonly string SettingsFile = Path.Combine(SettingsDir, "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public AppSettings CurrentSettings { get; private set; } = new();

    public Task LoadAsync()
    {
        try
        {
            if (File.Exists(SettingsFile))
            {
                var json = File.ReadAllText(SettingsFile);
                CurrentSettings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions)
                                  ?? new AppSettings();
            }
        }
        catch (Exception)
        {
            CurrentSettings = new AppSettings();
        }

        return Task.CompletedTask;
    }

    public Task SaveAsync()
    {
        try
        {
            if (!Directory.Exists(SettingsDir))
                Directory.CreateDirectory(SettingsDir);

            var json = JsonSerializer.Serialize(CurrentSettings, JsonOptions);

            // 先写临时文件，再原子替换
            var tmpFile = SettingsFile + ".tmp";
            File.WriteAllText(tmpFile, json);
            File.Move(tmpFile, SettingsFile, overwrite: true);
        }
        catch (Exception)
        {
            // 静默失败，不影响主流程
        }

        return Task.CompletedTask;
    }
}
