using LibVLCSharp.Shared;
using VideoNext.Wpf.Properties;
using VideoNext.Wpf.Services;
using VideoNext.Wpf.ViewModels;

namespace VideoNext.Wpf;

public partial class MainWindow : Window
{
    private readonly LibVLC _libVlc;
    private readonly LibVLCSharp.Shared.MediaPlayer _mediaPlayer;
    private readonly SelectFilesService _selectFilesService;
    private readonly PlayVideoService _playVideoService;

    public MainWindow()
    {
        Core.Initialize();
        _libVlc = new LibVLC();
        _mediaPlayer = new LibVLCSharp.Shared.MediaPlayer(_libVlc);
        // VLC 3.0.x игнорирует --avcodec-hw, переданный через конструктор LibVLC:
        // опцию нужно задавать пер-медиа (":avcodec-hw=none"). EnableHardwareDecoding = false
        // добавляет ровно её к каждому Media при воспроизведении.
        // Без этого D3D11VA-декодирование падает на новых GPU (RTX 50xx):
        // "hardware acceleration picture allocation failed" / "no frame!"
        _mediaPlayer.EnableHardwareDecoding = false;
        //_mediaPlayer.EnableMouseInput = false;
        _selectFilesService = new SelectFilesService();
        _playVideoService = new PlayVideoService(_libVlc, _mediaPlayer);

        InitializeComponent();        

        Width = Settings.Default.WindowWidth;
        Height = Settings.Default.WindowHeight;
        Left = Settings.Default.WindowLeft;
        Top = Settings.Default.WindowTop;
        WindowState = ParseWindowState(Settings.Default.WindowState);

        DataContext = new MainWindowViewModel(
            _selectFilesService,
            _playVideoService);
        VideoView.MediaPlayer = _mediaPlayer;
    }

    private static WindowState ParseWindowState(string state)
    {
        if (Enum.TryParse<WindowState>(state, out var windowState))
            return windowState;
        return WindowState.Normal;
    }

    private bool _isSeeking = false;
    private bool _wasPlayingBeforeSeek = false;

    private void ProgressSlider_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        _isSeeking = true;

        if (DataContext is MainWindowViewModel viewModel)
        {
            if (viewModel.PlayPauseIcon == "⏸")
            {
                _wasPlayingBeforeSeek = true;
                _playVideoService.Pause();
            }
        }
    }

    private void ProgressSlider_PreviewMouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        var slider = sender as Slider;
        if (slider == null || DataContext is not MainWindowViewModel viewModel)
        {
            _isSeeking = false;
            TimeTooltip.IsOpen = false;
            return;
        }

        viewModel.SeekCommand.Execute(slider.Value);
        TimeTooltip.IsOpen = false;

        if (_wasPlayingBeforeSeek)
        {
            _playVideoService.Play();
        }

        _isSeeking = false;
        _wasPlayingBeforeSeek = false;
    }

    private void ProgressSlider_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (!_isSeeking)
        {
            return;
        }

        var slider = sender as Slider;
        if (slider == null)
        {
            return;
        }

        var position = e.GetPosition(ProgressSlider);
        double value = (position.X / slider.ActualWidth) * slider.Maximum;
        value = Math.Max(0, Math.Min(value, slider.Maximum));

        var time = TimeSpan.FromMilliseconds(value);
        TimeTooltipText.Text = time.ToString(@"hh\:mm\:ss");

        TimeTooltip.HorizontalOffset = position.X - 30;
        TimeTooltip.IsOpen = true;
    }

    protected override void OnClosed(EventArgs e)
    {
        Settings.Default.WindowWidth = (int)Width;
        Settings.Default.WindowHeight = (int)Height;
        Settings.Default.WindowLeft = Left;
        Settings.Default.WindowTop = Top;
        Settings.Default.WindowState = WindowState.ToString();
        Settings.Default.Save();

        _mediaPlayer.Dispose();
        _libVlc.Dispose();
        base.OnClosed(e);
    }

    private void VideoOverlay_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {        
        if (DataContext is MainWindowViewModel viewModel)
        {
            viewModel.PlayPauseCommand.Execute(null);
        }
    }
}
