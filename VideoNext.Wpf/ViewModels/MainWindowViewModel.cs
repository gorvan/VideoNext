using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using VideoNext.Wpf.Services;

namespace VideoNext.Wpf.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    private readonly SelectFilesService _selectFilesService;
    private readonly PlayVideoService _playVideoService;
    private string _playPauseIcon = "▶";
    private string _volumeIcon = "🔊";
    private int _volume = 100;
    private int _previousVolume = 100;
    private string _currentFileName = "VideoNext";
    private string _windowTitlePrefix = "Play";
    private bool _isLoading = false;
    private bool _isFileSelected = false;
    private string _notificationMessage;
    private bool _isNotificationVisible;
    private DispatcherTimer _notificationTimer;
    private TimeSpan _currentTime;
    private TimeSpan _totalTime;
    private TimeSpan _totalDuration;
    private TimeSpan _currentPosition;
    private readonly DispatcherTimer _progressTimer;

    public string PlayPauseIcon
    {
        get => _playPauseIcon;
        set
        {
            if (_playPauseIcon == value)
            {
                return;
            }

            _playPauseIcon = value;
            OnPropertyChanged();
        }
    }

    public TimeSpan CurrentTime
    {
        get => _currentTime;
        set
        {
            if (_currentTime == value)
            {
                return;
            }

            _currentTime = value;
            OnPropertyChanged();
        }
    }

    public TimeSpan TotalTime
    {
        get => _totalTime;
        set
        {
            if (_totalTime == value)
            {
                return;
            }

            _totalTime = value;
            OnPropertyChanged();
        }
    }

    public TimeSpan TotalDuration
    {
        get => _totalDuration;
        set
        {
            if (_totalDuration == value)
            {
                return;
            }

            _totalDuration = value;
            OnPropertyChanged();
        }
    }

    public TimeSpan CurrentPosition
    {
        get => _currentPosition;
        set
        {
            if (_currentPosition == value)
            {
                return;
            }

            _currentPosition = value;
            OnPropertyChanged();
        }
    }

    public string CurrentFileName
    {
        get => _currentFileName;
        set
        {
            if (_currentFileName == value)
            {
                return;
            }
            _currentFileName = value;
            OnPropertyChanged();
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (_isLoading == value)
            {
                return;
            }
            _isLoading = value;
            OnPropertyChanged();
        }
    }

    public bool IsFileSelected
    {
        get => _isFileSelected;
        set
        {
            if (_isFileSelected == value)
            {
                return;
            }
            _isFileSelected = value;
            OnPropertyChanged();
        }
    }

    public string NotificationMessage
    {
        get => _notificationMessage;
        set
        {
            if (_notificationMessage == value)
            {
                return;
            }
            _notificationMessage = value;
            OnPropertyChanged();
        }
    }

    public bool IsNotificationVisible
    {
        get => _isNotificationVisible;
        set
        {
            if (_isNotificationVisible == value)
            {
                return;
            }
            _isNotificationVisible = value;
            OnPropertyChanged();
        }
    }
   
   
    public ICommand OpenFileCommand { get; private set; }
    public ICommand PlayPauseCommand { get; private set; }
    public ICommand StopCommand { get; private set; }
    public ICommand SeekCommand { get; private set; }
    public ICommand PlayNextCommand { get; private set; }
    public ICommand PlayBackCommand { get; private set; }
    public ICommand ToggleMuteCommand { get; private set; }
    public ICommand ChangeVolumeCommand { get; private set; }

    public string VolumeIcon
    {
        get => _volumeIcon;
        set
        {
            if (_volumeIcon == value)
            {
                return;
            }
            _volumeIcon = value;
            OnPropertyChanged();
        }
    }

    public int Volume
    {
        get => _volume;
        set
        {
            if (_volume == value)
            {
                return;
            }
            _volume = value;
            _playVideoService.Volume = value;
            UpdateVolumeIcon();
            OnPropertyChanged();
        }
    }

    public MainWindowViewModel(SelectFilesService selectFilesService, PlayVideoService playVideoService)
    {
        _selectFilesService = selectFilesService;
        _playVideoService = playVideoService;

        _progressTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(200), 
                                           DispatcherPriority.Background, 
                                           OnProgressTick, 
                                           Application.Current.Dispatcher);

        _notificationTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(3000),
                                           DispatcherPriority.Background,
                                           OnNotificationTick,
                                           Application.Current.Dispatcher);

        InitCommands();
        CurrentPosition = TimeSpan.Zero;
        TotalDuration = TimeSpan.FromMilliseconds(100);
        Volume = _playVideoService.Volume;
    }

    private void InitCommands()
    {
        OpenFileCommand = new RelayCommand(_ => OpenFile());
        PlayPauseCommand = new RelayCommand(_ => PlayPause());
        StopCommand = new RelayCommand(_ => Stop());
        SeekCommand = new RelayCommand(seekPosition => Seek(seekPosition));
        PlayNextCommand = new RelayCommand(_ => PlayNext());
        PlayBackCommand = new RelayCommand(_ => PlayBack());
        ToggleMuteCommand = new RelayCommand(_ => ToggleMute());
        ChangeVolumeCommand = new RelayCommand(_ => ChangeVolume());
    }

    private void UpdateVolumeIcon()
    {
        if (Volume == 0)
        {
            VolumeIcon = "🔇";
        }
        else
        {
            VolumeIcon = "🔊";
        }
    }

    private void ToggleMute()
    {
        if (_playVideoService == null) return;
        
        var currentVolume = _playVideoService.Volume;
        
        if (currentVolume == 0)
        {
            // Sound is muted, restore previous volume
            _playVideoService.Volume = _previousVolume;
            Volume = _previousVolume;
        }
        else
        {
            // Sound is on, save current volume and mute
            _previousVolume = _playVideoService.Volume;
            _playVideoService.Volume = 0;
            Volume = 0;
        }
    }

    private void ChangeVolume()
    {
        Volume = _playVideoService.Volume;
    }
    
    private void OpenFile()
    {
        var (files, selectedIndex) = _selectFilesService.SelectFiles();
        if (files.Count > 0 && selectedIndex >= 0)
        {
            var result = _playVideoService.StartPlayback(files, selectedIndex);
            if (result.IsSuccess)
            {              
                PlayPauseIcon = "⏸";
                TotalDuration = result.Duration;
                TotalTime = result.Duration;
                CurrentFileName = $"{_windowTitlePrefix}: {_playVideoService.CurrentFileName}";
                IsFileSelected = true;
            }
        }
    }

    private void PlayPause()
    {
        if (PlayPauseIcon == "▶")
        {
            var result = _playVideoService.Play();
            if(result.IsSuccess)
            {
                PlayPauseIcon = "⏸";
                TotalDuration = result.Duration;
                TotalTime = result.Duration;
            }            
        }
        else
        {
            _playVideoService.Pause();
            PlayPauseIcon = "▶";
        }
    }

    private void Stop()
    {
        _playVideoService.Stop();       
        PlayPauseIcon = "▶";
        IsFileSelected = false;
    }

    private void Seek(object? seekPosition)
    {
        if (seekPosition is double milliseconds && TotalDuration.TotalMilliseconds > 0)
        {
            var position = Math.Clamp(milliseconds, 0, TotalDuration.TotalMilliseconds);
            CurrentPosition = TimeSpan.FromMilliseconds(position);
            CurrentTime = TimeSpan.FromMilliseconds(position);
            _playVideoService.Position = (long)position;
        }
    }

    private void PlayNext()
    {
        var (isSuccess, fileName) = _playVideoService.PlayNext();
        if (isSuccess && !string.IsNullOrEmpty(fileName))
        {
            CurrentFileName = $"{_windowTitlePrefix}: {fileName}";
            IsFileSelected = true;
        }
        else
        {
            IsFileSelected = false;
            ShowNotification("Last file already loaded. End of list reached.");
        }
    }

    private void PlayBack()
    {
        var (isSuccess, fileName) = _playVideoService.PlayBack();
        if (isSuccess && !string.IsNullOrEmpty(fileName))
        {
            CurrentFileName = $"{_windowTitlePrefix}: {fileName}";
            IsFileSelected = true;
        }
        else
        {
            IsFileSelected = false;
            ShowNotification("First file already loaded. Beginning of list reached.");
        }
    }

    private void ShowNotification(string message)
    {
        NotificationMessage = message;
        IsNotificationVisible = true;
        _notificationTimer.Stop();
        _notificationTimer.Start();
    }

    private void OnNotificationTick(object? sender, EventArgs e)
    {
        _notificationTimer.Stop();
        IsNotificationVisible = false;
    }
   
    private void OnProgressTick(object? sender, EventArgs e)
    {
        if (_playVideoService.IsMediaLoaded)
        {
            var newLength = TimeSpan.FromMilliseconds(_playVideoService.Length);

            if (newLength != _totalDuration && newLength.TotalMilliseconds > 0)
            {
                TotalDuration = newLength;
                TotalTime = newLength;                
            }
            
            var newPosition = TimeSpan.FromMilliseconds(_playVideoService.Position);
            if (Math.Abs((newPosition - CurrentPosition).TotalMilliseconds) > 50)
            {
                CurrentPosition = newPosition;
                CurrentTime = newPosition;
            }
        }
    }
}