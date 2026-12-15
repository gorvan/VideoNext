using VideoNext.Wpf.Services;

namespace VideoNext.Wpf.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    private readonly SelectFilesService _selectFilesService;
    private readonly PlayVideoService _playVideoService;
    private int _volume = 100;
    private int _previousVolume = 100;
    private string _currentFileName = "VideoNext";
    private string _windowTitlePrefix = "Play";
    private bool _isLoading = false;
    private bool _isFileSelected = false;
    private string _notificationMessage = string.Empty;
    private bool _isNotificationVisible;
    private readonly DispatcherTimer _notificationTimer;
    private TimeSpan _currentPosition;
    private TimeSpan _totalDuration;
    private readonly DispatcherTimer _progressTimer;

    public string PlayPauseIcon
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            OnPropertyChanged();
        }
    } = "▶";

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


    public ICommand OpenFileCommand { get; private set; } = null!;
    public ICommand PlayPauseCommand { get; private set; } = null!;
    public ICommand StopCommand { get; private set; } = null!;
    public ICommand SeekCommand { get; private set; } = null!;
    public ICommand PlayNextCommand { get; private set; } = null!;
    public ICommand PlayBackCommand { get; private set; } = null!;
    public ICommand ToggleMuteCommand { get; private set; } = null!;

    public string VolumeIcon
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }
            field = value;
            OnPropertyChanged();
        }
    } = "🔊";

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

        _progressTimer.Start();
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
        if (Volume == 0)
        {
            Volume = _previousVolume;
        }
        else
        {
            _previousVolume = Volume;
            Volume = 0;
        }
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
                CurrentFileName = $"{_windowTitlePrefix}: {_playVideoService.CurrentFileName}";
                IsFileSelected = true;
            }
        }
    }

    private void PlayPause()
    {
        if (_totalDuration.TotalMilliseconds > 0 && _currentPosition >= _totalDuration)
        {
            return;
        }

        if (PlayPauseIcon == "▶")
        {
            var result = _playVideoService.Play();
            if (result.IsSuccess)
            {
                PlayPauseIcon = "⏸";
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
            _playVideoService.Position = (long)position;
        }
    }

    private void PlayNext()
    {
        ChangeFile(_playVideoService.PlayNext(), "Last file already loaded. End of list reached.");
    }

    private void PlayBack()
    {
        ChangeFile(_playVideoService.PlayBack(), "First file already loaded. Beginning of list reached.");
    }

    private void ChangeFile((bool IsSuccess, string FileName) result, string endOfListMessage)
    {
        if (result.IsSuccess && !string.IsNullOrEmpty(result.FileName))
        {
            PlayPauseIcon = "⏸";
            CurrentFileName = $"{_windowTitlePrefix}: {result.FileName}";
            IsFileSelected = true;
        }
        else
        {
            IsFileSelected = false;
            ShowNotification(endOfListMessage);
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
            }

            var newPosition = TimeSpan.FromMilliseconds(_playVideoService.Position);
            if (Math.Abs((newPosition - CurrentPosition).TotalMilliseconds) > 50)
            {
                CurrentPosition = newPosition;
            }
        }
    }
}