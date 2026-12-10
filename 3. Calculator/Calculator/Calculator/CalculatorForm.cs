using Calculator.Business.Models;
using Calculator.Business.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            var separator = new Button { Text = ",", Left = 93, Top = 313, Width = 75, Height = 59 };
            separator.Click += DigitButton_Click;
            Controls.Add(separator);
            var functions = new[] { "±", "√", "x²", "1/x", "%", "⌫" };
            for (var i = 0; i < functions.Length; i++)
            {
                var button = new Button { Text = functions[i], Left = 12 + i * 74, Top = 382, Width = 69, Height = 35 };
                button.Click += (sender, args) =>
                {
                    _calculatorService.PressUnary(_calculatorModel, ((Button)sender).Text);
                    DisplayResult();
                };
                Controls.Add(button);
            }
            ClientSize = new Size(ClientSize.Width, 430);
            KeyPreview = true;
            KeyPress += (sender, args) =>
            {
                if (char.IsDigit(args.KeyChar) || args.KeyChar == '.' || args.KeyChar == ',')
                    _calculatorService.PressDigit(_calculatorModel, args.KeyChar.ToString());
                else if (args.KeyChar == '\b') _calculatorService.PressUnary(_calculatorModel, "⌫");
                else return;
                DisplayResult();
                args.Handled = true;
            };
        }

        private void DigitButton_Click(object sender, EventArgs e)
        {
            var digitString = ((Button)sender).Text;
            _calculatorService.PressDigit(_calculatorModel, digitString);
            DisplayResult();
        }

        private void DisplayResult()
        {
            DisplayLabel.Text = _calculatorService.Display(_calculatorModel);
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
    }
}
