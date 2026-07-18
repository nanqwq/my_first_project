using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BreathingRelax.Models;
using BreathingRelax.Services.Interfaces;

namespace BreathingRelax.ViewModels;

/// <summary>
/// 设置窗口 ViewModel
/// </summary>
public partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;

    [ObservableProperty]
    private int _selectedDurationMinutes;

    [ObservableProperty]
    private int _selectedCycleCount;

    [ObservableProperty]
    private bool _isDarkTheme;

    [ObservableProperty]
    private string _selectedPatternName = string.Empty;

    [ObservableProperty]
    private string _selectedSoundName = string.Empty;

    [ObservableProperty]
    private double _soundVolume;

    // 选项列表
    public List<int> DurationOptions { get; } = [5, 10, 15, 20, 30];
    public List<int> CycleCountOptions { get; } = [10, 20, 30, 50];

    public SettingsViewModel(ISettingsService settingsService)
    {
        _settingsService = settingsService;

        var s = _settingsService.CurrentSettings;
        SelectedDurationMinutes = s.DefaultDurationMinutes;
        SelectedCycleCount = s.DefaultCycleCount;
        IsDarkTheme = s.IsDarkTheme;
        SelectedPatternName = s.SelectedPatternName;
        SelectedSoundName = s.SelectedSoundName;
        SoundVolume = s.SoundVolume;
    }

    [RelayCommand]
    private void Save()
    {
        var s = _settingsService.CurrentSettings;
        s.DefaultDurationMinutes = SelectedDurationMinutes;
        s.DefaultCycleCount = SelectedCycleCount;
        s.IsDarkTheme = IsDarkTheme;
        s.SelectedPatternName = SelectedPatternName;
        s.SelectedSoundName = SelectedSoundName;
        s.SoundVolume = SoundVolume;

        // 应用主题
        App.ApplyTheme(IsDarkTheme);

        _ = _settingsService.SaveAsync();

        CloseWindow();
    }

    [RelayCommand]
    private void ResetDefaults()
    {
        SelectedDurationMinutes = 10;
        SelectedCycleCount = 10;
        IsDarkTheme = true;
        SoundVolume = 0.7;
    }

    [RelayCommand]
    private void Cancel()
    {
        CloseWindow();
    }

    [RelayCommand]
    private void SelectDuration(int minutes)
    {
        SelectedDurationMinutes = minutes;
    }

    [RelayCommand]
    private void SelectCycles(int cycles)
    {
        SelectedCycleCount = cycles;
    }

    private void CloseWindow()
    {
        // 找到当前设置窗口并关闭
        foreach (System.Windows.Window win in System.Windows.Application.Current.Windows)
        {
            if (win is Views.SettingsWindow)
            {
                win.Close();
                return;
            }
        }
    }
}
