using Calculator.Business.Models;
using System;
using System.Globalization;

namespace Calculator.Business.Services
{
    public class CalculatorService
    {
        public void PressDigit(CalculatorModel model, string digitString)
        {
            model.ErrorMessage = null;

            if (!int.TryParse(digitString, out _))
            {
                return;
            }

            if (!model.IsLastDigitPressed || model.InputBuffer == "0")
            {
                model.InputBuffer = digitString;
            }
            else if (model.InputBuffer.Length < 15)
            {
                model.InputBuffer += digitString;
            }

            UpdateRegisterXFromBuffer(model);
            model.IsLastDigitPressed = true;
        }

        public void PressDecimal(CalculatorModel model)
        {
            model.ErrorMessage = null;

            if (!model.IsLastDigitPressed)
            {
                model.InputBuffer = "0,";
                model.IsLastDigitPressed = true;
            }
            else if (!model.InputBuffer.Contains(","))
            {
                model.InputBuffer += ",";
            }

            UpdateRegisterXFromBuffer(model);
        }

        public void PressBackspace(CalculatorModel model)
        {
            model.ErrorMessage = null;

            if (!model.IsLastDigitPressed) return;

            if (model.InputBuffer.Length > 1)
            {
                model.InputBuffer = model.InputBuffer.Substring(0, model.InputBuffer.Length - 1);
                if (model.InputBuffer == "-") model.InputBuffer = "0";
            }
            else
            {
                model.InputBuffer = "0";
            }

            UpdateRegisterXFromBuffer(model);
        }

        public void PressNegate(CalculatorModel model)
        {
            model.ErrorMessage = null;
            model.RegisterX = -model.RegisterX;
            model.InputBuffer = FormatNumber(model.RegisterX);
        }

        public void PressPercent(CalculatorModel model)
        {
            model.ErrorMessage = null;
            if (!string.IsNullOrEmpty(model.OperationCode))
            {
                model.RegisterX = model.RegisterY * (model.RegisterX / 100.0);
            }
            else
            {
                model.RegisterX = model.RegisterX / 100.0;
            }
            model.InputBuffer = FormatNumber(model.RegisterX);
            model.IsLastDigitPressed = false;
        }

        public void PressClear(CalculatorModel model)
        {
            model.RegisterX = 0;
            model.RegisterY = 0;
            model.OperationCode = null;
            model.InputBuffer = "0";
            model.ExpressionText = "";
            model.ErrorMessage = null;
            model.IsLastDigitPressed = false;
        }

        public void MoveXToY(CalculatorModel model)
        {
            model.RegisterY = model.RegisterX;
        }

        private bool CompleteOperation(CalculatorModel model, bool recordHistory)
        {
            if (string.IsNullOrEmpty(model.OperationCode)) return true;

            double left = model.RegisterY;
            double right = model.RegisterX;
            string op = model.OperationCode;
            double result = 0;

            switch (op)
            {
                case "+":
                    result = left + right;
                    break;
                case "-":
                    result = left - right;
                    break;
                case "*":
                    result = left * right;
                    break;
                case "/":
                    if (Math.Abs(right) < 1e-15)
                    {
                        model.ErrorMessage = "Деление на 0";
                        model.OperationCode = null;
                        model.IsLastDigitPressed = false;
                        return false;
                    }
                    result = left / right;
                    break;
            }

            model.RegisterX = result;
            model.InputBuffer = FormatNumber(result);

            if (recordHistory)
            {
                string record = $"{FormatNumber(left)} {op} {FormatNumber(right)} = {model.InputBuffer}";
                model.ExpressionText = $"{FormatNumber(left)} {op} {FormatNumber(right)} =";
                model.History.Insert(0, record);
            }

            return true;
        }

        public void PressOperation(CalculatorModel model, string operationCode)
        {
            model.ErrorMessage = null;

            if (model.IsLastDigitPressed && !string.IsNullOrEmpty(model.OperationCode))
            {
                if (!CompleteOperation(model, true)) return;
            }

            MoveXToY(model);
            model.OperationCode = operationCode;
            model.ExpressionText = $"{FormatNumber(model.RegisterY)} {operationCode}";
            model.IsLastDigitPressed = false;
        }

        public void PressEqual(CalculatorModel model)
        {
            model.ErrorMessage = null;
            if (!CompleteOperation(model, true)) return;

            model.OperationCode = null;
            model.IsLastDigitPressed = false;
        }

        public void PressSquareRoot(CalculatorModel model)
        {
            model.ErrorMessage = null;
            if (model.RegisterX < 0)
            {
                model.ErrorMessage = "Неверный ввод";
                model.IsLastDigitPressed = false;
                return;
            }

            double val = model.RegisterX;
            model.RegisterX = Math.Sqrt(val);
            model.InputBuffer = FormatNumber(model.RegisterX);
            model.ExpressionText = $"√({FormatNumber(val)})";
            model.History.Insert(0, $"√({FormatNumber(val)}) = {model.InputBuffer}");
            model.IsLastDigitPressed = false;
        }

        public void PressSquare(CalculatorModel model)
        {
            model.ErrorMessage = null;
            double val = model.RegisterX;
            model.RegisterX = val * val;
            model.InputBuffer = FormatNumber(model.RegisterX);
            model.ExpressionText = $"sqr({FormatNumber(val)})";
            model.History.Insert(0, $"({FormatNumber(val)})² = {model.InputBuffer}");
            model.IsLastDigitPressed = false;
        }

        public void PressReciprocal(CalculatorModel model)
        {
            model.ErrorMessage = null;
            if (Math.Abs(model.RegisterX) < 1e-15)
            {
                model.ErrorMessage = "Деление на 0";
                model.IsLastDigitPressed = false;
                return;
            }

            double val = model.RegisterX;
            model.RegisterX = 1.0 / val;
            model.InputBuffer = FormatNumber(model.RegisterX);
            model.ExpressionText = $"1/({FormatNumber(val)})";
            model.History.Insert(0, $"1/({FormatNumber(val)}) = {model.InputBuffer}");
            model.IsLastDigitPressed = false;
        }

        public void LoadFromHistory(CalculatorModel model, string historyEntry)
        {
            int eqIndex = historyEntry.LastIndexOf('=');
            if (eqIndex >= 0 && eqIndex + 1 < historyEntry.Length)
            {
                string resultStr = historyEntry.Substring(eqIndex + 1).Trim();
                model.InputBuffer = resultStr;
                UpdateRegisterXFromBuffer(model);
                model.ExpressionText = historyEntry.Substring(0, eqIndex + 1).Trim();
                model.ErrorMessage = null;
                model.IsLastDigitPressed = false;
            }
        }

        private void UpdateRegisterXFromBuffer(CalculatorModel model)
        {
            string normalized = model.InputBuffer.Replace(',', '.');
            if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
            {
                model.RegisterX = val;
            }
        }

        private string FormatNumber(double value)
        {
            return Math.Round(value, 10).ToString("G15").Replace('.', ',');
        }
    }
}
