namespace BreathingRelax.Models;

/// <summary>
/// 背景音效选项
/// </summary>
public class SoundOption
{
    public string Name { get; init; } = string.Empty;
    public string FileName { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;

    public override string ToString() => Name;
}
