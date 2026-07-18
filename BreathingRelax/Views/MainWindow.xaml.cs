using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Input;

namespace BreathingRelax.Views;

/// <summary>
/// 主窗口代码后置：窗口拖动、模式切换 UI 更新
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = App.Services.GetRequiredService<ViewModels.MainViewModel>();

        // 窗口加载时更新模式按钮样式
        Loaded += (_, _) => UpdateModeButtonStyles();
    }

    /// <summary>窗口拖动</summary>
    private void Window_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
            DragMove();
    }

    /// <summary>关闭按钮</summary>
    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    /// <summary>切换到按时长模式</summary>
    private void BtnDuration_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.MainViewModel vm)
        {
            vm.IsDurationMode = true;
            UpdateModeButtonStyles();
        }
    }

    /// <summary>切换到按轮次模式</summary>
    private void BtnCycle_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.MainViewModel vm)
        {
            vm.IsDurationMode = false;
            UpdateModeButtonStyles();
        }
    }

    /// <summary>高亮当前选中的模式按钮</summary>
    private void UpdateModeButtonStyles()
    {
        if (DataContext is ViewModels.MainViewModel vm)
        {
            if (vm.IsDurationMode)
            {
                BtnDuration.Background = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(0x35, 0x35, 0x60));
                BtnDuration.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(0xE8, 0xE8, 0xF0));
                BtnCycle.Background = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(0x25, 0x25, 0x45));
                BtnCycle.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(0x90, 0x90, 0xB0));
            }
            else
            {
                BtnCycle.Background = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(0x35, 0x35, 0x60));
                BtnCycle.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(0xE8, 0xE8, 0xF0));
                BtnDuration.Background = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(0x25, 0x25, 0x45));
                BtnDuration.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(0x90, 0x90, 0xB0));
            }
        }
    }
}
