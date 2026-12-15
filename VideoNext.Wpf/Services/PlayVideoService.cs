using System;
using System.IO;
using LibVLCSharp.Shared;
using MediaPlayer = LibVLCSharp.Shared.MediaPlayer;
using Path = System.IO.Path;

namespace VideoNext.Wpf.Services;

public sealed class PlayVideoService
{
    private readonly LibVLC _libVlc;
    private readonly MediaPlayer _mediaPlayer;
    private string _filePath = string.Empty;
    private long _mediaDuration = 0;
    private List<string> _files = [];
    private int _currentFileIndex = 0;

    public bool IsMediaLoaded => _mediaPlayer.Media != null;
    public long Length => _mediaPlayer.Length;
    public string CurrentFileName => Path.GetFileName(_filePath) ?? string.Empty;

    public long Position
    {
        get => _mediaPlayer.Time;
        set
        {
            if (value >= 0)
            {
                _mediaPlayer.Time = value;
            }
        }
    }

    public int Volume
    {
        get => _mediaPlayer.Volume;
        set => _mediaPlayer.Volume = Math.Clamp(value, 0, 100);
    }

    public PlayVideoService(LibVLC libVlc, MediaPlayer mediaPlayer)
    {
        _libVlc = libVlc;
        _mediaPlayer = mediaPlayer;
    }

    public (bool IsSuccess, TimeSpan Duration) StartPlayback(string filePath)
    {
        _filePath = filePath;
        using var media = new Media(_libVlc, new Uri(filePath));
        var isSuccess = _mediaPlayer.Play(media);
        _mediaDuration = _mediaPlayer.Length;
        return (isSuccess, TimeSpan.FromMilliseconds(_mediaDuration));
    }

    public (bool IsSuccess, TimeSpan Duration) StartPlayback(IEnumerable<string> files, int currentIndex)
    {
        _files = files.ToList();
        _currentFileIndex = currentIndex;
        return StartPlayback(_files[_currentFileIndex]);
    }

    public void Pause()
    {
        _mediaPlayer.Pause();
    }

    public (bool IsSuccess, TimeSpan Duration) Play()
    {
        if (string.IsNullOrWhiteSpace(_filePath))
        {
            return (false, TimeSpan.Zero);
        }

        _mediaPlayer.Play();

        return (true, TimeSpan.FromMilliseconds(_mediaDuration));
    }

    public void Stop()
    {
        _mediaPlayer.Stop();
        _mediaDuration = 0;
    }

    public (bool IsSuccess, string FileName) PlayNext()
    {
        return _currentFileIndex < _files.Count - 1
            ? PlayFileAt(_currentFileIndex + 1)
            : (false, string.Empty);
    }

    public (bool IsSuccess, string FileName) PlayBack()
    {
        return _currentFileIndex > 0
            ? PlayFileAt(_currentFileIndex - 1)
            : (false, string.Empty);
    }

    private (bool IsSuccess, string FileName) PlayFileAt(int index)
    {
        if (index < 0 || index >= _files.Count)
        {
            return (false, string.Empty);
        }

        _currentFileIndex = index;
        var result = StartPlayback(_files[index]);
        return (result.IsSuccess, CurrentFileName);
    }
}
