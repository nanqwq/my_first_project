using BreathingRelax.Models;

namespace BreathingRelax.Services.Interfaces;

/// <summary>
/// 设置持久化服务接口
/// </summary>
public interface ISettingsService
{
    AppSettings CurrentSettings { get; }
    Task LoadAsync();
    Task SaveAsync();
}
