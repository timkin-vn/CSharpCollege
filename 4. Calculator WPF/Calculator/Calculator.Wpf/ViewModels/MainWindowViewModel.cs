using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;

namespace Calculator.Wpf.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private static readonly CultureInfo Format = CultureInfo.InvariantCulture;
        private string _entry = "0";
        private double _left;
        private double _memory;
        private string _operation;
        private bool _replace = true;
        private bool _hasRight;
        private string _error;

        public event PropertyChangedEventHandler PropertyChanged;

        public string DisplayValue => _error ?? _entry;
        public ObservableCollection<HistoryItem> History { get; } = new ObservableCollection<HistoryItem>();

        private double Value => double.Parse(_entry, Format);

        public void PressDigit(string digit)
        {
            if (_error != null) PressClear();
            if (_replace)
            {
                _entry = "0";
                _replace = false;
            }
            if (_entry.Length >= 16 || (digit == "." && _entry.Contains("."))) return;
            _entry = _entry == "0" && digit != "." ? digit : _entry + digit;
            _hasRight = true;
            Refresh();
        }

        public void PressClear()
        {
            _entry = "0";
            _error = _operation = null;
            _replace = true;
            _hasRight = false;
            Refresh();
        }

        public void PressOperatin(string operation)
        {
            if (_error != null) return;
            if (_operation != null && (_hasRight || operation == "="))
            {
                var right = Value;
                double result;
                switch (_operation)
                {
                    case "+": result = _left + right; break;
                    case "-": result = _left - right; break;
                    case "*": result = _left * right; break;
                    default: result = _left / right; break;
                }
                if (double.IsNaN(result) || double.IsInfinity(result))
                {
                    _error = _operation == "/" && right == 0 ? "Деление на ноль" : "Число вне диапазона";
                    Refresh();
                    return;
                }
                History.Insert(0, new HistoryItem($"{_left} {_operation} {right} = {result}", result));
                _entry = result.ToString("R", Format);
            }

            _left = Value;
            _operation = operation == "=" ? null : operation;
            _replace = true;
            _hasRight = false;
            Refresh();
        }

        public void PressAction(string action)
        {
            switch (action)
            {
                case "MC": _memory = 0; break;
                case "MR": UseValue(_memory); break;
                case "M+": if (_error == null) SetMemory(_memory + Value); break;
                case "M-": if (_error == null) SetMemory(_memory - Value); break;
                case "CE":
                    _entry = "0";
                    _error = null;
                    _replace = _hasRight = true;
                    break;
                case "⌫":
                    if (_error == null && !_replace && _entry.Length > 0)
                        _entry = _entry.Length == 1 ? "0" : _entry.Substring(0, _entry.Length - 1);
                    break;
            }
            Refresh();
        }

        public void UseValue(double value)
        {
            if (_error != null) PressClear();
            _entry = value.ToString("R", Format);
            _replace = _hasRight = true;
            Refresh();
        }

        private void SetMemory(double value)
        {
            if (!double.IsInfinity(value) && !double.IsNaN(value)) _memory = value;
        }

        private void Refresh()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DisplayValue)));
        }

        public class HistoryItem
        {
            public string Expression { get; }
            public double Result { get; }

            public HistoryItem(string expression, double result)
            {
                Expression = expression;
                Result = result;
            }
        }
    }
}
