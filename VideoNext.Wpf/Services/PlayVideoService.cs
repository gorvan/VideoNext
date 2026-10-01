using System;
using System.IO;
using LibVLCSharp.Shared;

namespace VideoNext.Wpf.Services;

public sealed class PlayVideoService
{
    private readonly LibVLC _libVlc;
    private readonly LibVLCSharp.Shared.MediaPlayer _mediaPlayer;
    private string _filePath = string.Empty;
    private long _mediaDuration = 0;
    private List<string> _files = [];
    private int _currentFileIndex = 0;
    public bool IsMediaLoaded => _mediaPlayer?.Media != null;
    public long Length => _mediaPlayer?.Length ?? 0;
    public string CurrentFileName => System.IO.Path.GetFileName(_filePath) ?? string.Empty;

    public long Position 
    { 
        get => _mediaPlayer?.Time ?? 0; 
        set 
        { 
            if (_mediaPlayer != null && value >= 0) 
                _mediaPlayer.Time = value; 
        } 
    }

    public int Volume
    {
        get => _mediaPlayer?.Volume ?? 100;
        set
        {
            if (_mediaPlayer != null)
            {
                _mediaPlayer.Volume = Math.Clamp(value, 0, 100);
            }
        }
    }

    public PlayVideoService(LibVLC libVlc, LibVLCSharp.Shared.MediaPlayer mediaPlayer)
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
        _mediaPlayer.Time = 0;  
        _mediaDuration = 0;   
    }

    public (bool IsSuccess, string FileName) PlayNext()
    {
        if (_files.Count == 0 || _currentFileIndex < 0)
        {
            return (false, string.Empty);
        }

        if (_currentFileIndex < _files.Count - 1)
        {            
            _currentFileIndex++;
            var result = StartPlayback(_files[_currentFileIndex]);
            return (result.IsSuccess, CurrentFileName);
        }

        return (false, string.Empty);
    }

    public (bool IsSuccess, string FileName) PlayBack()
    {
        if (_files.Count == 0 || _currentFileIndex < 0)
        {
            return (false, string.Empty);
        }

        if (_currentFileIndex > 0)
        {
            _currentFileIndex--;
            var result = StartPlayback(_files[_currentFileIndex]);
            return (result.IsSuccess, CurrentFileName);
        }

        return (false, string.Empty);
    }
}
