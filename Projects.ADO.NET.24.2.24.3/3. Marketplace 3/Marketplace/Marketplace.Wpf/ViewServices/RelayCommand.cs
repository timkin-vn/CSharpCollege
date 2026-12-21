using System.Windows;
using System.Windows.Input;

namespace Marketplace.Wpf.ViewServices;

public class RelayCommand : ICommand
{
    readonly Action<object?> execute;
    readonly Func<bool>? allowed;
    bool running;
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public RelayCommand(Action action,Func<bool>? canExecute=null) : this(_=>action(),canExecute) { }
    public RelayCommand(Action<object?> action, Func<bool>? canExecute=null)
    {
        execute=action;
        allowed=canExecute;
    }

    public bool CanExecute(object? parameter) => !running && (allowed?.Invoke() ?? true);
    public void Execute(object? parameter)
    {
        if(!CanExecute(parameter)) return;
        running=true;
        try { execute(parameter); }
        catch (Exception ex)
        {
            var reason=ex.GetBaseException();
            var message=reason switch
            {
                Npgsql.PostgresException { SqlState:"23505" } => "Запись уже существует.",
                Npgsql.NpgsqlException => "Ошибка PostgreSQL. Проверьте подключение и обновите данные.",
                _ => reason.Message
            };
            MessageBox.Show(message,"Интернет-магазин",MessageBoxButton.OK,MessageBoxImage.Warning);
        }
        finally
        {
            running=false;
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
