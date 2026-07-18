using System.Diagnostics;
using BreathingRelax.Models;
using BreathingRelax.Services.Interfaces;

namespace BreathingRelax.Services;

/// <summary>
/// 呼吸训练核心引擎：状态机 + 计时 + 缩放计算
/// </summary>
public class BreathingSessionService : IBreathingSessionService
{
    private readonly Stopwatch _stopwatch = new();
    private SessionMode _mode;
    private TimeSpan _duration;
    private int _targetCycles;

    private double _elapsedPaused;      // 暂停时累计已流逝的时间
    private double _pauseStartedAt;     // 暂停开始时的 stopwatch 时间
    private bool _isPaused;

    private BreathingPhase _lastPhase;
    private int _lastCompletedCycles;

    // 缩放范围
    private const double MinScale = 0.4;
    private const double MaxScale = 1.0;

    public BreathingPatternDefinition CurrentPattern { get; private set; } = null!;
    public BreathingPhaseType CurrentPhaseType { get; private set; }
    public BreathingPhase CurrentPhase { get; private set; }
    public double PhaseProgress { get; private set; }
    public double CurrentScale { get; private set; } = MinScale;
    public int CompletedCycles { get; private set; }
    public TimeSpan ElapsedTotal => TimeSpan.FromSeconds(_elapsedPaused);
    public TimeSpan RemainingTime { get; private set; }
    public bool IsRunning => _stopwatch.IsRunning;
    public bool IsPaused => _isPaused;

    public event Action<BreathingPhaseType>? PhaseChanged;
    public event Action? CycleCompleted;
    public event Action? SessionCompleted;

    /// <summary>按轮次模式开始</summary>
    public void Start(int totalCycles)
    {
        _mode = SessionMode.CycleCount;
        _targetCycles = totalCycles;
        _duration = TimeSpan.Zero;
        StartInternal();
    }

    /// <summary>按时长模式开始</summary>
    public void Start(TimeSpan duration)
    {
        _mode = SessionMode.Duration;
        _duration = duration;
        _targetCycles = 0;
        StartInternal();
    }

    private void StartInternal()
    {
        if (CurrentPattern == null!)
            throw new InvalidOperationException("未设置呼吸模式");

        _elapsedPaused = 0;
        _lastPhase = BreathingPhase.HoldAfterExhale;
        CurrentPhase = BreathingPhase.Inhale;
        CurrentPhaseType = BreathingPhaseType.Inhale;
        PhaseProgress = 0;
        CurrentScale = MinScale;
        CompletedCycles = 0;
        _lastCompletedCycles = 0;
        _isPaused = false;
        _pauseStartedAt = 0;

        RemainingTime = _mode == SessionMode.Duration
            ? _duration
            : TimeSpan.FromSeconds(CurrentPattern.TotalCycleSeconds * _targetCycles);

        _stopwatch.Restart();
    }

    public void Pause()
    {
        if (!_stopwatch.IsRunning) return;
        _isPaused = true;
        _pauseStartedAt = _stopwatch.Elapsed.TotalSeconds;
        _stopwatch.Stop();
    }

    public void Resume()
    {
        if (_isPaused)
        {
            _isPaused = false;
            _stopwatch.Start();
        }
    }

    public void Stop()
    {
        _stopwatch.Stop();
        _isPaused = false;
        _elapsedPaused = 0;
    }

    public void ChangePattern(BreathingPatternDefinition newPattern)
    {
        CurrentPattern = newPattern;
    }

    /// <summary>
    /// 每帧调用一次：计算当前阶段、进度和圆圈缩放值
    /// </summary>
    public void Update()
    {
        if (!_stopwatch.IsRunning) return;
        if (CurrentPattern == null!) return;

        // 计算实际流逝时间（排除暂停）
        var totalElapsed = _isPaused
            ? _pauseStartedAt
            : _stopwatch.Elapsed.TotalSeconds;

        _elapsedPaused = totalElapsed;

        var cycleDuration = CurrentPattern.TotalCycleSeconds;
        if (cycleDuration <= 0) return;

        var elapsedInCycle = totalElapsed % cycleDuration;

        // 遍历阶段找到当前位置
        var accumulated = 0.0;
        var foundPhase = BreathingPhase.Inhale;
        var phaseProgress = 0.0;

        foreach (BreathingPhase phase in Enum.GetValues<BreathingPhase>())
        {
            var phaseDuration = CurrentPattern.GetPhaseDuration(phase);
            if (phaseDuration <= 0) continue;

            if (elapsedInCycle < accumulated + phaseDuration)
            {
                foundPhase = phase;
                phaseProgress = (elapsedInCycle - accumulated) / phaseDuration;
                break;
            }

            accumulated += phaseDuration;
            foundPhase = phase; // 如果是最长阶段的 fallback
            phaseProgress = 1.0;
        }

        // 计算圆圈缩放值
        var scale = foundPhase switch
        {
            BreathingPhase.Inhale => MinScale + phaseProgress * (MaxScale - MinScale),
            BreathingPhase.HoldAfterInhale => MaxScale,
            BreathingPhase.Exhale => MaxScale - phaseProgress * (MaxScale - MinScale),
            BreathingPhase.HoldAfterExhale => MinScale,
            _ => MinScale
        };

        CurrentPhase = foundPhase;
        CurrentPhaseType = foundPhase switch
        {
            BreathingPhase.Inhale => BreathingPhaseType.Inhale,
            BreathingPhase.HoldAfterInhale or BreathingPhase.HoldAfterExhale => BreathingPhaseType.Hold,
            BreathingPhase.Exhale => BreathingPhaseType.Exhale,
            _ => BreathingPhaseType.Inhale
        };
        PhaseProgress = phaseProgress;
        CurrentScale = scale;

        // 检测阶段切换
        if (foundPhase != _lastPhase)
        {
            PhaseChanged?.Invoke(CurrentPhaseType);
            _lastPhase = foundPhase;
        }

        // 检测周期完成
        CompletedCycles = (int)(totalElapsed / cycleDuration);
        if (CompletedCycles > _lastCompletedCycles)
        {
            _lastCompletedCycles = CompletedCycles;
            CycleCompleted?.Invoke();
        }

        // 计算剩余时间
        if (_mode == SessionMode.Duration)
        {
            var remaining = _duration.TotalSeconds - totalElapsed;
            RemainingTime = remaining > 0 ? TimeSpan.FromSeconds(remaining) : TimeSpan.Zero;

            if (remaining <= 0)
            {
                SessionCompleted?.Invoke();
                _stopwatch.Stop();
            }
        }
        else
        {
            var remainingCycles = _targetCycles - CompletedCycles;
            RemainingTime = TimeSpan.FromSeconds(remainingCycles * cycleDuration);

            if (CompletedCycles >= _targetCycles && _targetCycles > 0)
            {
                SessionCompleted?.Invoke();
                _stopwatch.Stop();
            }
        }
    }
}

/// <summary>训练模式</summary>
internal enum SessionMode
{
    Duration,
    CycleCount
}
