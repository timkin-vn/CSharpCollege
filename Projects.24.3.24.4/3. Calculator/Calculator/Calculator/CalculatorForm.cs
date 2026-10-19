using Calculator.Business.Models;
using Calculator.Business.Services;
using System;
using System.Windows.Forms;

namespace Calculator
{
    public partial class CalculatorForm : Form
    {
        private CalculatorModel _calculatorModel = new CalculatorModel();
        private CalculatorService _calculatorService = new CalculatorService();

        public CalculatorForm()
        {
            InitializeComponent();
        }

        private void DigitButton_Click(object sender, EventArgs e)
        {
            var digitString = ((Button)sender).Text;
            _calculatorService.PressDigit(_calculatorModel, digitString);
            DisplayResult();
        }

        private void DisplayResult()
        {
            DisplayLabel.Text = _calculatorModel.RegisterX.ToString();
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            _calculatorService.PressClear(_calculatorModel);
            DisplayResult();
        }

        private void MoveXToYButton_Click(object sender, EventArgs e)
        {
            _calculatorService.PressMoveXToY(_calculatorModel);
            DisplayResult();
        }

        private void OperationButton_Click(object sender, EventArgs e)
        {
            var operationCode = ((Button)sender).Text;
            _calculatorService.PressOperation(_calculatorModel, operationCode);
            DisplayResult();
        }

        private void DotButton_Click(object sender, EventArgs e)
        {
            if (double.TryParse(DisplayLabel.Text, out double num))
            {
                if (num >= 0)
                {
                    long result = (long)Math.Sqrt(num);

                    _calculatorService.PressClear(_calculatorModel);

                    _calculatorService.PressDigit(_calculatorModel, result.ToString());

                    DisplayResult();
                }
            }
        }

        private void SignButton_Click(object sender, EventArgs e)
        {
            _calculatorService.PressOperation(_calculatorModel, "+/-");
            DisplayResult();
        }
    }
}
