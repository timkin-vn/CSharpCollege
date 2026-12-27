using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Marketplace.Common.BusinessModels;

namespace Marketplace.Wpf.ViewServices
{
    public class ProductCommand : ICommand
    {
        private Action<Product> _execute;
        private Predicate<Product> _canExecute;

        public ProductCommand(Action<Product> execute, Predicate<Product> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return _canExecute?.Invoke(parameter as Product) ?? true;
        }

        public void Execute(object? parameter)
        {
            _execute(parameter as Product);
        }

        public void OnCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
