using CommunityToolkit.Mvvm.ComponentModel;

namespace BreathingRelax.Models;

/// <summary>
/// 应用设置，支持可观察绑定，持久化到 JSON
/// </summary>
public partial class AppSettings : ObservableObject
{
    [ObservableProperty]
    private string _selectedPatternName = "盒式呼吸";

    [ObservableProperty]
    private string _selectedSoundName = "无";

    [ObservableProperty]
    private double _soundVolume = 0.7;

    [ObservableProperty]
    private bool _isDarkTheme = true;

    [ObservableProperty]
    private int _defaultDurationMinutes = 10;

    [ObservableProperty]
    private int _defaultCycleCount = 10;
}
