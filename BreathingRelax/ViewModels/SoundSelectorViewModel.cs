using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BreathingRelax.Models;
using System.Collections.ObjectModel;

namespace BreathingRelax.ViewModels;

/// <summary>
/// 音效选择器子 VM
/// </summary>
public partial class SoundSelectorViewModel : ObservableObject
{
    public ObservableCollection<SoundOption> Sounds { get; } = [];

    [ObservableProperty]
    private SoundOption? _selectedSound;

    public SoundSelectorViewModel()
    {
        // 加载默认音效列表
        var defaults = Helpers.BreathingPatternHelper.GetDefaultSounds();
        foreach (var sound in defaults)
            Sounds.Add(sound);

        SelectedSound = Sounds.FirstOrDefault();
    }
}
