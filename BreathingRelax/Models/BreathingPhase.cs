namespace BreathingRelax.Models;

/// <summary>
/// 呼吸详细阶段：吸-屏-呼-屏
/// </summary>
public enum BreathingPhase
{
    Inhale,            // 吸气
    HoldAfterInhale,   // 吸气后屏息
    Exhale,            // 呼气
    HoldAfterExhale    // 呼气后屏息
}
