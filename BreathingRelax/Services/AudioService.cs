using System.Diagnostics;
using System.IO;
using BreathingRelax.Services.Interfaces;
using NAudio.Wave;

namespace BreathingRelax.Services;

/// <summary>
/// 基于 NAudio 的白噪音播放服务
/// </summary>
public class AudioService : IAudioService, IDisposable
{
    private IWavePlayer? _outputDevice;
    private LoopStream? _loopStream;
    private WaveChannel32? _volumeStream;
    private string _soundsDirectory = string.Empty;
    private double _targetVolume = 1.0;
    private bool _disposed;

    // 淡入淡出相关
    private IWavePlayer? _fadeOutDevice;
    private WaveChannel32? _fadeOutStream;
    private System.Windows.Threading.DispatcherTimer? _fadeTimer;

    public bool IsPlaying => _outputDevice?.PlaybackState == PlaybackState.Playing;
    public string? CurrentSoundName { get; private set; }
    public bool IsMuted { get; private set; }

    public double Volume
    {
        get => _targetVolume;
        set
        {
            _targetVolume = Math.Clamp(value, 0, 1);
            if (_volumeStream != null && !IsMuted)
                _volumeStream.Volume = (float)_targetVolume;
        }
    }

    public void LoadSounds(string soundsDirectory)
    {
        _soundsDirectory = soundsDirectory;
    }

    public void Play(string soundFileName)
    {
        if (string.IsNullOrEmpty(soundFileName))
        {
            Stop();
            return;
        }

        var filePath = Path.Combine(_soundsDirectory, soundFileName);
        if (!File.Exists(filePath))
        {
            // 也尝试在当前目录查找
            filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Sounds", soundFileName);
            if (!File.Exists(filePath))
                return;
        }

        StopCurrentPlayback();

        try
        {
            var reader = new AudioFileReader(filePath);
            _loopStream = new LoopStream(reader);
            _volumeStream = new WaveChannel32(_loopStream)
            {
                Volume = IsMuted ? 0f : (float)_targetVolume,
                PadWithZeroes = false
            };

            _outputDevice = new WaveOutEvent();
            _outputDevice.Init(_volumeStream);
            _outputDevice.Play();

            CurrentSoundName = soundFileName;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"播放音频失败: {ex.Message}");
        }
    }

    public void CrossFadeTo(string soundFileName, double fadeDurationSeconds = 1.0)
    {
        if (string.IsNullOrEmpty(soundFileName))
        {
            Stop();
            return;
        }

        // 保存旧播放器用于淡出
        _fadeOutDevice = _outputDevice;
        _fadeOutStream = _volumeStream;

        // 启动新音效
        var filePath = Path.Combine(_soundsDirectory, soundFileName);
        if (!File.Exists(filePath))
        {
            filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Sounds", soundFileName);
            if (!File.Exists(filePath))
                return;
        }

        try
        {
            var reader = new AudioFileReader(filePath);
            _loopStream = new LoopStream(reader);
            _volumeStream = new WaveChannel32(_loopStream)
            {
                Volume = 0f,  // 从 0 开始淡入
                PadWithZeroes = false
            };

            _outputDevice = new WaveOutEvent();
            _outputDevice.Init(_volumeStream);
            _outputDevice.Play();

            CurrentSoundName = soundFileName;

            // 启动淡入淡出定时器
            StartFadeTimer(fadeDurationSeconds);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"淡入淡出切换失败: {ex.Message}");
        }
    }

    private void StartFadeTimer(double durationSeconds)
    {
        _fadeTimer?.Stop();

        var steps = 20;
        var interval = (int)(durationSeconds * 1000 / steps);
        var volumeStep = (float)(_targetVolume / steps);

        var currentStep = 0;
        _fadeTimer = new System.Windows.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(interval)
        };

        _fadeTimer.Tick += (_, _) =>
        {
            currentStep++;

            // 淡入新音效
            if (_volumeStream != null)
            {
                var newVol = Math.Min(volumeStep * currentStep, (float)_targetVolume);
                if (!IsMuted)
                    _volumeStream.Volume = newVol;
            }

            // 淡出旧音效
            if (_fadeOutStream != null)
            {
                var oldVol = Math.Max((float)_targetVolume - volumeStep * currentStep, 0f);
                if (!IsMuted)
                    _fadeOutStream.Volume = oldVol;
            }

            // 淡出完成
            if (currentStep >= steps)
            {
                _fadeTimer?.Stop();

                // 停止旧播放器
                _fadeOutDevice?.Stop();
                _fadeOutDevice?.Dispose();
                _fadeOutStream?.Dispose();
                _fadeOutDevice = null;
                _fadeOutStream = null;
            }
        };

        _fadeTimer.Start();
    }

    public void Stop()
    {
        _fadeTimer?.Stop();
        StopCurrentPlayback();
        CurrentSoundName = null;
    }

    public void SetMute(bool mute)
    {
        IsMuted = mute;
        if (_volumeStream != null)
            _volumeStream.Volume = mute ? 0f : (float)_targetVolume;
    }

    private void StopCurrentPlayback()
    {
        _outputDevice?.Stop();
        _outputDevice?.Dispose();
        _loopStream?.Dispose();
        _volumeStream?.Dispose();
        _outputDevice = null;
        _loopStream = null;
        _volumeStream = null;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Stop();
        _fadeOutDevice?.Dispose();
        _fadeOutStream?.Dispose();
    }
}

/// <summary>
/// 无缝循环 WaveStream 包装器
/// </summary>
internal class LoopStream : WaveStream
{
    private readonly WaveStream _sourceStream;

    public LoopStream(WaveStream sourceStream)
    {
        _sourceStream = sourceStream;
    }

    public override WaveFormat WaveFormat => _sourceStream.WaveFormat;

    public override long Length => long.MaxValue; // 无限长

    public override long Position
    {
        get => _sourceStream.Position;
        set => _sourceStream.Position = value;
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        var totalRead = 0;
        while (totalRead < count)
        {
            var read = _sourceStream.Read(buffer, offset + totalRead, count - totalRead);
            if (read == 0)
            {
                // 到达结尾，回到开头
                _sourceStream.Position = 0;
                continue;
            }
            totalRead += read;
        }
        return totalRead;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _sourceStream.Dispose();
        base.Dispose(disposing);
    }
}
