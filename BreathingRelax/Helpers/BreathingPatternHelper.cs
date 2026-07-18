using BreathingRelax.Models;
using System.Windows.Media;

namespace BreathingRelax.Helpers;

/// <summary>
/// 呼吸模式工厂：提供所有内置呼吸模式
/// </summary>
public static class BreathingPatternHelper
{
    public static List<BreathingPatternDefinition> GetAllPatterns() =>
    [
        new()
        {
            Name = "盒式呼吸",
            Description = "4秒吸气 - 4秒屏息 - 4秒呼气 - 4秒屏息",
            InhaleSeconds = 4,
            HoldAfterInhaleSeconds = 4,
            ExhaleSeconds = 4,
            HoldAfterExhaleSeconds = 4,
            AccentColor = Color.FromRgb(100, 180, 255)  // 柔和蓝
        },
        new()
        {
            Name = "4-7-8 放松",
            Description = "4秒吸气 - 7秒屏息 - 8秒呼气",
            InhaleSeconds = 4,
            HoldAfterInhaleSeconds = 7,
            ExhaleSeconds = 8,
            HoldAfterExhaleSeconds = 0,
            AccentColor = Color.FromRgb(160, 120, 220)  // 柔和紫
        },
        new()
        {
            Name = "腹式深呼吸",
            Description = "5秒吸气 - 2秒屏息 - 5秒呼气",
            InhaleSeconds = 5,
            HoldAfterInhaleSeconds = 2,
            ExhaleSeconds = 5,
            HoldAfterExhaleSeconds = 0,
            AccentColor = Color.FromRgb(80, 200, 160)  // 柔和绿
        },
        new()
        {
            Name = "连贯呼吸",
            Description = "5.5秒吸气 - 5.5秒呼气，无缝循环",
            InhaleSeconds = 5.5,
            HoldAfterInhaleSeconds = 0,
            ExhaleSeconds = 5.5,
            HoldAfterExhaleSeconds = 0,
            AccentColor = Color.FromRgb(255, 180, 100)  // 柔和橙
        }
    ];

    public static BreathingPatternDefinition? GetPatternByName(string name) =>
        GetAllPatterns().FirstOrDefault(p => p.Name == name);

    public static List<SoundOption> GetDefaultSounds() =>
    [
        new() { Name = "无", FileName = "", Category = "关闭" },
        new() { Name = "雨声", FileName = "rain.wav", Category = "天气" },
        new() { Name = "海浪", FileName = "ocean.wav", Category = "海洋" },
        new() { Name = "森林", FileName = "forest.wav", Category = "自然" },
        new() { Name = "篝火", FileName = "campfire.wav", Category = "自然" },
        new() { Name = "溪流", FileName = "stream.wav", Category = "水流" },
    ];
}
