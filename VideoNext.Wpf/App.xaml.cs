using System;
using System.Windows;
using System.Windows.Threading;

namespace VideoNext.Wpf;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        // Глобальная обработка необработанных исключений
        DispatcherUnhandledException += (s, args) =>
        {
            var message = $"Ошибка приложения:\n\n{args.Exception.Message}\n\n\nПодробности: {args.Exception.InnerException}";
            MessageBox.Show(message, "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
            this.Shutdown(1);
        };

        AppDomain.CurrentDomain.UnhandledException += (s, args) =>
        {
            var exception = args.ExceptionObject as Exception;
            MessageBox.Show(null,
                $"Необработанное исключение:\n\n{exception}",
                "Критическая ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        };

        base.OnStartup(e);
    }
}

