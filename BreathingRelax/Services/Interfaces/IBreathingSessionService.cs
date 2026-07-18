using BreathingRelax.Models;

namespace BreathingRelax.Services.Interfaces;

/// <summary>
/// 呼吸训练会话服务接口
/// </summary>
public interface IBreathingSessionService
{
    BreathingPatternDefinition CurrentPattern { get; }
    BreathingPhaseType CurrentPhaseType { get; }
    BreathingPhase CurrentPhase { get; }
    double PhaseProgress { get; }
    double CurrentScale { get; }
    int CompletedCycles { get; }
    TimeSpan ElapsedTotal { get; }
    TimeSpan RemainingTime { get; }
    bool IsRunning { get; }
    bool IsPaused { get; }

    event Action<BreathingPhaseType>? PhaseChanged;
    event Action? CycleCompleted;
    event Action? SessionCompleted;

    void Start(int totalCycles);
    void Start(TimeSpan duration);
    void Pause();
    void Resume();
    void Stop();
    void ChangePattern(BreathingPatternDefinition newPattern);
    void Update();
}
