using System.Windows.Input;

namespace Marketplace.Wpf.ViewServices
{
    public class ParamCommand<T> : ICommand
    {
        private readonly Action<T> _execute;

        public ParamCommand(Action<T> execute) => _execute = execute;

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter)
        {
            if (parameter is T value)
            {
                _execute(value);
            }
        }
    }
}
