using System;
using System.Windows.Input;

namespace VideoNext.Wpf.ViewModels;

public sealed class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public RelayCommand(Action<object?> execute)
    {
        _execute = execute;
    }

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter) => _execute(parameter);
}
