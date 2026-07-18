using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using BreathingRelax.Helpers;
using BreathingRelax.Models;
using BreathingRelax.Services.Interfaces;

namespace BreathingRelax.ViewModels;

/// <summary>
/// 主窗口 ViewModel：动画驱动、命令绑定、状态管理
/// </summary>
public partial class MainViewModel : ObservableObject, IDisposable
{
    private readonly IBreathingSessionService _sessionService;
    private readonly IAudioService _audioService;
    private readonly ISettingsService _settingsService;
    private readonly DispatcherTimer _animationTimer;
    private bool _disposed;

    // ================================================================
    // 可观察属性（绑定到 View）
    // ================================================================

    /// <summary>呼吸圆圈缩放</summary>
    [ObservableProperty]
    private double _circleScale = 0.4;

    /// <summary>当前阶段文字（中文）</summary>
    [ObservableProperty]
    private string _currentPhaseText = "准备开始";

    /// <summary>剩余时间 / 进度文字</summary>
    [ObservableProperty]
    private string _remainingTimeText = "00:00";

    /// <summary>剩余时间（秒），用于 Slider 等控件</summary>
    [ObservableProperty]
    private double _remainingSeconds;

    /// <summary>总时长（秒）</summary>
    [ObservableProperty]
    private double _totalSeconds;

    /// <summary>是否正在运行</summary>
    [ObservableProperty]
    private bool _isRunning;

    /// <summary>是否暂停</summary>
    [ObservableProperty]
    private bool _isPaused;

    /// <summary>模式名称（按时长/按轮次）</summary>
    [ObservableProperty]
    private string _modeDisplayText = "按时长 · 10 分钟";

    /// <summary>进度百分比（0~100）</summary>
    [ObservableProperty]
    private double _progressPercent;

    /// <summary>音量</summary>
    [ObservableProperty]
    private double _volume = 0.7;

    // ================================================================
    // 集合
    // ================================================================

    public ObservableCollection<BreathingPatternDefinition> Patterns { get; } = [];
    public ObservableCollection<SoundOption> Sounds { get; } = [];

    [ObservableProperty]
    private BreathingPatternDefinition? _selectedPattern;

    [ObservableProperty]
    private SoundOption? _selectedSound;

    // ================================================================
    // 时长/轮次快捷选项
    // ================================================================
    public ObservableCollection<int> DurationOptions { get; } = [5, 10, 15, 20, 30];
    public ObservableCollection<int> CycleCountOptions { get; } = [10, 20, 30, 50];

    [ObservableProperty]
    private int _selectedDurationMinutes = 10;

    [ObservableProperty]
    private int _selectedCycleCount = 10;

    /// <summary>训练模式：true=按时长, false=按轮次</summary>
    [ObservableProperty]
    private bool _isDurationMode = true;

    // ================================================================
    // 构造函数
    // ================================================================

    public MainViewModel(
        IBreathingSessionService sessionService,
        IAudioService audioService,
        ISettingsService settingsService)
    {
        _sessionService = sessionService;
        _audioService = audioService;
        _settingsService = settingsService;

        // 加载呼吸模式列表
        foreach (var pattern in BreathingPatternHelper.GetAllPatterns())
            Patterns.Add(pattern);

        // 加载音效列表
        foreach (var sound in BreathingPatternHelper.GetDefaultSounds())
            Sounds.Add(sound);

        // 加载用户设置
        var settings = _settingsService.CurrentSettings;
        SelectedPattern = Patterns.FirstOrDefault(p => p.Name == settings.SelectedPatternName)
                          ?? Patterns.First();
        SelectedSound = Sounds.FirstOrDefault(s => s.Name == settings.SelectedSoundName)
                        ?? Sounds.First();
        Volume = settings.SoundVolume;
        SelectedDurationMinutes = settings.DefaultDurationMinutes;
        SelectedCycleCount = settings.DefaultCycleCount;

        // 初始化音频目录
        var soundsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Sounds");
        _audioService.LoadSounds(soundsDir);

        // 应用初始模式
        if (SelectedPattern != null)
            _sessionService.ChangePattern(SelectedPattern);

        // 订阅服务事件
        _sessionService.PhaseChanged += OnPhaseChanged;
        _sessionService.CycleCompleted += OnCycleCompleted;
        _sessionService.SessionCompleted += OnSessionCompleted;

        // 动画定时器 ~60fps
        _animationTimer = new DispatcherTimer(
            TimeSpan.FromMilliseconds(16),
            DispatcherPriority.Render,
            OnAnimationTick,
            System.Windows.Application.Current?.Dispatcher
                ?? System.Windows.Threading.Dispatcher.CurrentDispatcher);

        UpdateModeDisplay();
    }

    // ================================================================
    // 动画更新循环
    // ================================================================

    private void OnAnimationTick(object? sender, EventArgs e)
    {
        _sessionService.Update();

        CircleScale = _sessionService.CurrentScale;
        RemainingSeconds = _sessionService.RemainingTime.TotalSeconds;

        // 格式化剩余时间
        var rm = _sessionService.RemainingTime;
        RemainingTimeText = rm.TotalSeconds > 0
            ? rm.ToString(@"mm\:ss")
            : "00:00";

        // 进度百分比
        if (IsDurationMode && TotalSeconds > 0)
        {
            ProgressPercent = Math.Max(0, 100 - (RemainingSeconds / TotalSeconds * 100));
        }
        else if (!IsDurationMode && SelectedCycleCount > 0)
        {
            ProgressPercent = (double)_sessionService.CompletedCycles / SelectedCycleCount * 100;
        }
    }

    // ================================================================
    // 事件回调
    // ================================================================

    private void OnPhaseChanged(BreathingPhaseType phase)
    {
        CurrentPhaseText = phase switch
        {
            BreathingPhaseType.Inhale => "吸气",
            BreathingPhaseType.Hold => "屏息",
            BreathingPhaseType.Exhale => "呼气",
            _ => ""
        };
    }

    private void OnCycleCompleted()
    {
        // 可以在这里加一个微妙的提示音或震动反馈
    }

    private void OnSessionCompleted()
    {
        IsRunning = false;
        IsPaused = false;
        CurrentPhaseText = "练习完成 🎉";
    }

    // ================================================================
    // 命令：开始 / 暂停 / 停止
    // ================================================================

    [RelayCommand]
    private void Start()
    {
        if (SelectedPattern == null) return;

        _sessionService.ChangePattern(SelectedPattern);

        if (IsDurationMode)
        {
            TotalSeconds = SelectedDurationMinutes * 60;
            _sessionService.Start(TimeSpan.FromMinutes(SelectedDurationMinutes));
        }
        else
        {
            _sessionService.Start(SelectedCycleCount);
            TotalSeconds = SelectedPattern.TotalCycleSeconds * SelectedCycleCount;
        }

        IsRunning = true;
        IsPaused = false;
        ProgressPercent = 0;

        // 开始播放背景音效
        if (SelectedSound != null && !string.IsNullOrEmpty(SelectedSound.FileName))
            _audioService.Play(SelectedSound.FileName);
    }

    [RelayCommand]
    private void PauseOrResume()
    {
        if (IsPaused)
        {
            _sessionService.Resume();
            IsPaused = false;
            IsRunning = true;
        }
        else
        {
            _sessionService.Pause();
            IsPaused = true;
            IsRunning = true; // 仍算在训练中
        }
    }

    [RelayCommand]
    private void Stop()
    {
        _sessionService.Stop();
        _audioService.Stop();
        IsRunning = false;
        IsPaused = false;
        CircleScale = 0.4;
        ProgressPercent = 0;
        CurrentPhaseText = "准备开始";
        RemainingTimeText = "00:00";
        RemainingSeconds = 0;
    }

    // ================================================================
    // 命令：切换模式 / 音效
    // ================================================================

    partial void OnSelectedPatternChanged(BreathingPatternDefinition? value)
    {
        if (value == null) return;
        _sessionService.ChangePattern(value);

        // 更新设置
        _settingsService.CurrentSettings.SelectedPatternName = value.Name;
        _ = _settingsService.SaveAsync();
    }

    partial void OnSelectedSoundChanged(SoundOption? value)
    {
        if (value == null) return;

        if (IsRunning && !string.IsNullOrEmpty(value.FileName) &&
            value.FileName != _audioService.CurrentSoundName)
        {
            _audioService.CrossFadeTo(value.FileName);
        }
        else if (!IsRunning && !string.IsNullOrEmpty(value.FileName))
        {
            _audioService.Play(value.FileName);
        }
        else if (string.IsNullOrEmpty(value.FileName))
        {
            _audioService.Stop();
        }

        _settingsService.CurrentSettings.SelectedSoundName = value.Name;
        _ = _settingsService.SaveAsync();
    }

    partial void OnVolumeChanged(double value)
    {
        _audioService.Volume = value;
        _settingsService.CurrentSettings.SoundVolume = value;
        _ = _settingsService.SaveAsync();
    }

    partial void OnSelectedDurationMinutesChanged(int value)
    {
        _settingsService.CurrentSettings.DefaultDurationMinutes = value;
        _ = _settingsService.SaveAsync();
        UpdateModeDisplay();
    }

    partial void OnSelectedCycleCountChanged(int value)
    {
        _settingsService.CurrentSettings.DefaultCycleCount = value;
        _ = _settingsService.SaveAsync();
        UpdateModeDisplay();
    }

    partial void OnIsDurationModeChanged(bool value)
    {
        UpdateModeDisplay();
    }

    /// <summary>切换训练模式</summary>
    [RelayCommand]
    private void ToggleMode()
    {
        IsDurationMode = !IsDurationMode;
    }

    /// <summary>选择时长</summary>
    [RelayCommand]
    private void SelectDuration(int minutes)
    {
        SelectedDurationMinutes = minutes;
    }

    /// <summary>选择轮次</summary>
    [RelayCommand]
    private void SelectCycles(int cycles)
    {
        SelectedCycleCount = cycles;
    }

    /// <summary>选择呼吸模式</summary>
    [RelayCommand]
    private void SelectBreathingPattern(BreathingPatternDefinition? pattern)
    {
        if (pattern == null) return;
        SelectedPattern = pattern;
    }

    private void UpdateModeDisplay()
    {
        ModeDisplayText = IsDurationMode
            ? $"按时长 · {SelectedDurationMinutes} 分钟"
            : $"按轮次 · {SelectedCycleCount} 轮";
    }

    // ================================================================
    // 打开设置窗口
    // ================================================================

    [RelayCommand]
    private void OpenSettings()
    {
        var settingsWindow = new Views.SettingsWindow
        {
            Owner = System.Windows.Application.Current.MainWindow
        };
        settingsWindow.ShowDialog();

        // 设置窗口关闭后，刷新音效和音量
        var settings = _settingsService.CurrentSettings;
        Volume = settings.SoundVolume;
        if (SelectedSound?.Name != settings.SelectedSoundName)
        {
            SelectedSound = Sounds.FirstOrDefault(s => s.Name == settings.SelectedSoundName);
        }
    }

    // ================================================================
    // Dispose
    // ================================================================

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _animationTimer.Stop();
        _sessionService.PhaseChanged -= OnPhaseChanged;
        _sessionService.CycleCompleted -= OnCycleCompleted;
        _sessionService.SessionCompleted -= OnSessionCompleted;

        GC.SuppressFinalize(this);
    }
}
