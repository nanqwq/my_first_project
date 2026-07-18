using System.Windows.Media;

namespace BreathingRelax.Models;

/// <summary>
/// 呼吸模式定义：各阶段时长 + 视觉配色
/// </summary>
public class BreathingPatternDefinition
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public double InhaleSeconds { get; init; }
    public double HoldAfterInhaleSeconds { get; init; }
    public double ExhaleSeconds { get; init; }
    public double HoldAfterExhaleSeconds { get; init; }
    public Color AccentColor { get; init; }

    public double TotalCycleSeconds =>
        InhaleSeconds + HoldAfterInhaleSeconds + ExhaleSeconds + HoldAfterExhaleSeconds;

    /// <summary>
    /// 获取指定阶段的时长（秒）
    /// </summary>
    public double GetPhaseDuration(BreathingPhase phase) => phase switch
    {
        BreathingPhase.Inhale => InhaleSeconds,
        BreathingPhase.HoldAfterInhale => HoldAfterInhaleSeconds,
        BreathingPhase.Exhale => ExhaleSeconds,
        BreathingPhase.HoldAfterExhale => HoldAfterExhaleSeconds,
        _ => 0
    };
}
