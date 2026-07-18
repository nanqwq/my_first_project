using BreathingRelax.Services;
using BreathingRelax.Services.Interfaces;
using BreathingRelax.ViewModels;
using BreathingRelax.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace BreathingRelax;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public App()
    {
        // 全局异常处理
        DispatcherUnhandledException += (_, e) =>
        {
            MessageBox.Show($"未处理的异常:\n{e.Exception.Message}",
                "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        };
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            var ex = e.ExceptionObject as Exception;
            MessageBox.Show($"严重错误:\n{ex?.Message}",
                "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        };

        // 使用 ServiceCollection 而非 Generic Host（Host 与 WPF 生命周期冲突）
        var services = new ServiceCollection();

        // 服务（单例）
        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddSingleton<IAudioService, AudioService>();
        services.AddSingleton<IBreathingSessionService, BreathingSessionService>();

        // ViewModels
        services.AddSingleton<MainViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<SoundSelectorViewModel>();

        // 窗口
        services.AddSingleton<MainWindow>();

        Services = services.BuildServiceProvider();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            // 加载并应用主题
            var settings = Services.GetRequiredService<ISettingsService>();
            settings.LoadAsync().GetAwaiter().GetResult();
            ApplyTheme(settings.CurrentSettings.IsDarkTheme);

            // 启动主窗口
            var mainWindow = Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"启动失败:\n{ex.Message}\n\n{ex.StackTrace}",
                "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        try
        {
            var audioService = Services.GetRequiredService<IAudioService>();
            audioService.Stop();

            var settings = Services.GetRequiredService<ISettingsService>();
            settings.SaveAsync().GetAwaiter().GetResult();
        }
        catch { /* 忽略退出时的异常 */ }

        base.OnExit(e);
    }

    /// <summary>
    /// 运行时切换主题
    /// </summary>
    public static void ApplyTheme(bool isDark)
    {
        var themeName = isDark ? "DarkTheme.xaml" : "LightTheme.xaml";
        var themeUri = new Uri($"Resources/Styles/{themeName}", UriKind.Relative);

        var oldTheme = Current.Resources.MergedDictionaries
            .FirstOrDefault(d => d.Source?.OriginalString.Contains("Theme") == true);
        if (oldTheme != null)
            Current.Resources.MergedDictionaries.Remove(oldTheme);

        var newTheme = new ResourceDictionary { Source = themeUri };
        Current.Resources.MergedDictionaries.Add(newTheme);
    }
}
