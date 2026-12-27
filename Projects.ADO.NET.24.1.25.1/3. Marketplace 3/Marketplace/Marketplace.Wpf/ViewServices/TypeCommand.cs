using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Marketplace.Wpf.ViewServices
{
    public class TypeCommand<T> : ICommand
    {
        private Action<T> _execute;
        private Predicate<T> _canExecute;

        public TypeCommand(Action<T> execute, Predicate<T> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => _canExecute?.Invoke((T)parameter) ?? true;

        public void Execute(object? parameter) => _execute((T)parameter);


        public void OnCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
