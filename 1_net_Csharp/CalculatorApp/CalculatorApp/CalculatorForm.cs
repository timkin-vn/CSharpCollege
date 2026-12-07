using CalculatorApp.Models;
using CalculatorApp.Services;
using System;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class CalculatorForm : Form
    {
        private readonly CalculatorModel _model = new CalculatorModel();
        private readonly CalculatorService _service = new CalculatorService();

        public CalculatorForm()
        {
            InitializeComponent();
            UpdateDisplay();
        }

        // Общий метод для всех цифровых кнопок (0-9)
        private void DigitButton_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                _service.PressDigit(_model, button.Text);
                UpdateDisplay();
            }
        }

        // Метод для кнопок операций (+, -, *, /)
        private void OperationButton_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                _service.PressOperation(_model, button.Text);
                UpdateDisplay();
            }
        }

        // Кнопка Равно (=)
        private void EqualButton_Click(object sender, EventArgs e)
        {
            _service.PressEqual(_model);
            UpdateDisplay();
        }

        // Кнопка Сброс (C)
        private void ClearButton_Click(object sender, EventArgs e)
        {
            _service.PressClear(_model);
            UpdateDisplay();
        }

        // Кнопка удаления последнего символа (Backspace)
        private void BackspaceButton_Click(object sender, EventArgs e)
        {
            _service.PressBackspace(_model);
            UpdateDisplay();
        }

        // Кнопка Запятая/Точка (Decimal Separator)
        private void DotButton_Click(object sender, EventArgs e)
        {
            _service.PressDecimalSeparator(_model);
            UpdateDisplay();
        }

        // Кнопка смены знака (+/-)
        private void ToggleSignButton_Click(object sender, EventArgs e)
        {
            _service.PressToggleSign(_model);
            UpdateDisplay();
        }

        // Кнопка Процент (%)
        private void PercentButton_Click(object sender, EventArgs e)
        {
            _service.PressPercent(_model);
            UpdateDisplay();
        }

        // Кнопка Корень (√)
        private void RootButton_Click(object sender, EventArgs e)
        {
            _service.PressSquareRoot(_model);
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            // TextBox или Label экрана калькулятора
            if (CalcDisplay != null)
            {
                CalcDisplay.Text = _model.DisplayText;
            }
        }
    }
}
