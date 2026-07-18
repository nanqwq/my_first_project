using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Input;

namespace BreathingRelax.Views;

/// <summary>
/// 设置窗口代码后置
/// </summary>
public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
        DataContext = App.Services.GetRequiredService<ViewModels.SettingsViewModel>();

        Loaded += (_, _) => UpdateThemeButtonStyles();
    }

    private void Window_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
            DragMove();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void BtnDarkTheme_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.SettingsViewModel vm)
        {
            vm.IsDarkTheme = true;
            UpdateThemeButtonStyles();
        }
    }

    private void BtnLightTheme_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.SettingsViewModel vm)
        {
            vm.IsDarkTheme = false;
            UpdateThemeButtonStyles();
        }
    }

    private void UpdateThemeButtonStyles()
    {
        if (DataContext is ViewModels.SettingsViewModel vm)
        {
            var activeColor = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(0x35, 0x35, 0x60));
            var activeFg = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(0xE8, 0xE8, 0xF0));
            var inactiveColor = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(0x25, 0x25, 0x45));
            var inactiveFg = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(0x90, 0x90, 0xB0));

            if (vm.IsDarkTheme)
            {
                BtnDarkTheme.Background = activeColor;
                BtnDarkTheme.Foreground = activeFg;
                BtnLightTheme.Background = inactiveColor;
                BtnLightTheme.Foreground = inactiveFg;
            }
            else
            {
                BtnLightTheme.Background = activeColor;
                BtnLightTheme.Foreground = activeFg;
                BtnDarkTheme.Background = inactiveColor;
                BtnDarkTheme.Foreground = inactiveFg;
            }
        }
    }
}
