using System.ComponentModel;
using System.Runtime.CompilerServices;
using project4.calc.Models;
using project4.calc.Services;

namespace project4.calc.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly CalculatorModel _model;
        private readonly CalculatorService _service;

        public MainWindowViewModel()
        {
            _model = new CalculatorModel();
            _service = new CalculatorService();
            _service.PressClear(_model);
        }

        public string DisplayText => _model.DisplayText;

        public void ExecuteCommand(string parameter)
        {
            switch (parameter)
            {
                case "C":
                    _service.PressClear(_model);
                    break;
                case "⌫":
                    _service.PressBackspace(_model);
                    break;
                case "%":
                    _service.PressPercent(_model);
                    break;
                case "√":
                    _service.PressSquareRoot(_model);
                    break;
                case "+/-":
                    _service.PressToggleSign(_model);
                    break;
                case ",":
                    _service.PressDecimalSeparator(_model);
                    break;
                case "=":
                    _service.PressEqual(_model);
                    break;
                case "+":
                case "-":
                case "*":
                case "/":
                    _service.PressOperation(_model, parameter);
                    break;
                default:
                    _service.PressDigit(_model, parameter);
                    break;
            }

            OnPropertyChanged(nameof(DisplayText));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
