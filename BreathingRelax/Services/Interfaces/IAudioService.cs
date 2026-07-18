namespace BreathingRelax.Services.Interfaces;

/// <summary>
/// 音频播放服务接口
/// </summary>
public interface IAudioService
{
    bool IsPlaying { get; }
    string? CurrentSoundName { get; }
    double Volume { get; set; }
    bool IsMuted { get; }

    /// <summary>加载音效文件列表</summary>
    void LoadSounds(string soundsDirectory);

    /// <summary>播放指定音效（循环）</summary>
    void Play(string soundFileName);

    /// <summary>停止播放</summary>
    void Stop();

    /// <summary>淡入淡出切换到新音效</summary>
    void CrossFadeTo(string soundFileName, double fadeDurationSeconds = 1.0);

    /// <summary>静音/取消静音</summary>
    void SetMute(bool mute);
}
