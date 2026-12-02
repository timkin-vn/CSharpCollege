using Calculator.Business.Models;
using Calculator.Business.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;

namespace Calculator.Wpf.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private CalculatorModel _calculatorModel = new CalculatorModel();
        private CalculatorService _calculatorService = new CalculatorService();

        private string _inputBuffer = "0";
        private string _expression = "";
        private double _leftOperand = 0;
        private string _pendingOperation = null;
        private bool _isNewInput = true;
        private string _errorText = null;
        private bool _isLightTheme = false;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<string> History { get; } = new ObservableCollection<string>();

        public string Result => _errorText ?? _inputBuffer;

        public bool HasError => _errorText != null;

        public string Expression
        {
            get => _expression;
            private set { _expression = value; OnPropertyChanged(nameof(Expression)); }
        }

        // Цвета и текст для переключения темы (Тёмная / Светлая)
        public string WindowBg => _isLightTheme ? "#F4F4F5" : "#18181B";
        public string PanelBg => _isLightTheme ? "#FFFFFF" : "#202024";
        public string DigitBtnBg => _isLightTheme ? "#E4E4E7" : "#2D2D34";
        public string FuncBtnBg => _isLightTheme ? "#D4D4D8" : "#3F3F46";
        public string PrimaryText => _isLightTheme ? "#18181B" : "#FFFFFF";
        public string SecondaryText => _isLightTheme ? "#71717A" : "#A1A1AA";
        public string ThemeButtonText => _isLightTheme ? "🌙 Тёмная" : "☀ Светлая";

        public void ToggleTheme()
        {
            _isLightTheme = !_isLightTheme;
            OnPropertyChanged(nameof(WindowBg));
            OnPropertyChanged(nameof(PanelBg));
            OnPropertyChanged(nameof(DigitBtnBg));
            OnPropertyChanged(nameof(FuncBtnBg));
            OnPropertyChanged(nameof(PrimaryText));
            OnPropertyChanged(nameof(SecondaryText));
            OnPropertyChanged(nameof(ThemeButtonText));
        }

        private double ParseBuffer()
        {
            string norm = _inputBuffer.Replace(',', '.');
            return double.TryParse(norm, NumberStyles.Any, CultureInfo.InvariantCulture, out double val) ? val : 0;
        }

        private string FormatNumber(double val)
        {
            if (double.IsNaN(val) || double.IsInfinity(val))
            {
                _errorText = "Деление на 0";
                return "0";
            }
            return Math.Round(val, 10).ToString("G15").Replace('.', ',');
        }

        public void PressDigit(string digitString)
        {
            _errorText = null;
            if (_isNewInput || _inputBuffer == "0")
            {
                _inputBuffer = digitString;
                _isNewInput = false;
            }
            else if (_inputBuffer.Length < 15)
            {
                _inputBuffer += digitString;
            }
            NotifyAll();
        }

        public void PressDecimal()
        {
            _errorText = null;
            if (_isNewInput)
            {
                _inputBuffer = "0,";
                _isNewInput = false;
            }
            else if (!_inputBuffer.Contains(","))
            {
                _inputBuffer += ",";
            }
            NotifyAll();
        }

        public void PressBackspace()
        {
            _errorText = null;
            if (_isNewInput) return;

            if (_inputBuffer.Length > 1)
            {
                _inputBuffer = _inputBuffer.Substring(0, _inputBuffer.Length - 1);
                if (_inputBuffer == "-") _inputBuffer = "0";
            }
            else
            {
                _inputBuffer = "0";
            }
            NotifyAll();
        }

        public void PressNegate()
        {
            _errorText = null;
            double val = -ParseBuffer();
            _inputBuffer = FormatNumber(val);
            NotifyAll();
        }

        public void PressPercent()
        {
            _errorText = null;
            double current = ParseBuffer();
            double res = !string.IsNullOrEmpty(_pendingOperation)
                ? _leftOperand * (current / 100.0)
                : current / 100.0;

            _inputBuffer = FormatNumber(res);
            _isNewInput = true;
            NotifyAll();
        }

        public void PressClear()
        {
            _calculatorService.PressClear(_calculatorModel);
            _inputBuffer = "0";
            _leftOperand = 0;
            _pendingOperation = null;
            _errorText = null;
            _isNewInput = true;
            Expression = "";
            NotifyAll();
        }

        public void PressOperation(string operationCode)
        {
            _errorText = null;
            double current = ParseBuffer();

            if (operationCode == "=")
            {
                if (!string.IsNullOrEmpty(_pendingOperation))
                {
                    string leftStr = FormatNumber(_leftOperand);
                    string rightStr = FormatNumber(current);
                    double res = Calculate(_leftOperand, current, _pendingOperation);

                    if (_errorText == null)
                    {
                        _inputBuffer = FormatNumber(res);
                        Expression = $"{leftStr} {_pendingOperation} {rightStr} =";
                        History.Insert(0, $"{leftStr} {_pendingOperation} {rightStr} = {_inputBuffer}");
                    }

                    _pendingOperation = null;
                    _isNewInput = true;
                }
                NotifyAll();
                return;
            }

            if (!string.IsNullOrEmpty(_pendingOperation) && !_isNewInput)
            {
                string leftStr = FormatNumber(_leftOperand);
                string rightStr = FormatNumber(current);
                double res = Calculate(_leftOperand, current, _pendingOperation);

                if (_errorText != null)
                {
                    _pendingOperation = null;
                    _isNewInput = true;
                    NotifyAll();
                    return;
                }

                _leftOperand = res;
                _inputBuffer = FormatNumber(res);
                History.Insert(0, $"{leftStr} {_pendingOperation} {rightStr} = {_inputBuffer}");
            }
            else
            {
                _leftOperand = current;
            }

            _pendingOperation = operationCode;
            Expression = $"{FormatNumber(_leftOperand)} {operationCode}";
            _isNewInput = true;
            NotifyAll();
        }

        private double Calculate(double a, double b, string op)
        {
            switch (op)
            {
                case "+": return a + b;
                case "-": return a - b;
                case "*": return a * b;
                case "/":
                    if (Math.Abs(b) < 1e-15)
                    {
                        _errorText = "Деление на 0";
                        return 0;
                    }
                    return a / b;
                default: return b;
            }
        }

        public void PressSquareRoot()
        {
            _errorText = null;
            double val = ParseBuffer();
            if (val < 0)
            {
                _errorText = "Неверный ввод";
                NotifyAll();
                return;
            }
            string valStr = FormatNumber(val);
            _inputBuffer = FormatNumber(Math.Sqrt(val));
            Expression = $"√({valStr})";
            History.Insert(0, $"√({valStr}) = {_inputBuffer}");
            _isNewInput = true;
            NotifyAll();
        }

        public void PressSquare()
        {
            _errorText = null;
            double val = ParseBuffer();
            string valStr = FormatNumber(val);
            _inputBuffer = FormatNumber(val * val);
            Expression = $"sqr({valStr})";
            History.Insert(0, $"({valStr})² = {_inputBuffer}");
            _isNewInput = true;
            NotifyAll();
        }

        public void PressReciprocal()
        {
            _errorText = null;
            double val = ParseBuffer();
            if (Math.Abs(val) < 1e-15)
            {
                _errorText = "Деление на 0";
                NotifyAll();
                return;
            }
            string valStr = FormatNumber(val);
            _inputBuffer = FormatNumber(1.0 / val);
            Expression = $"1/({valStr})";
            History.Insert(0, $"1/({valStr}) = {_inputBuffer}");
            _isNewInput = true;
            NotifyAll();
        }

        public void LoadFromHistory(string entry)
        {
            if (string.IsNullOrEmpty(entry)) return;
            int eqIndex = entry.LastIndexOf('=');
            if (eqIndex >= 0 && eqIndex + 1 < entry.Length)
            {
                _inputBuffer = entry.Substring(eqIndex + 1).Trim();
                Expression = entry.Substring(0, eqIndex + 1).Trim();
                _errorText = null;
                _isNewInput = true;
                NotifyAll();
            }
        }

        public void ClearHistory()
        {
            History.Clear();
        }

        private void NotifyAll()
        {
            OnPropertyChanged(nameof(Result));
            OnPropertyChanged(nameof(HasError));
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
