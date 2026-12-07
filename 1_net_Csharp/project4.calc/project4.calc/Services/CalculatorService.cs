using project4.calc.Models;
using System;
using System.Globalization;

namespace project4.calc.Services

{
    public class CalculatorService
    {
        private readonly string _decimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

        public void PressDigit(CalculatorModel calculatorModel, string digitString)
        {
            if (string.IsNullOrEmpty(digitString) || digitString.Length != 1 || !char.IsDigit(digitString[0])) return;

            if (calculatorModel.DisplayText.Equals("Ошибка", StringComparison.Ordinal))
            {
                PressClear(calculatorModel);
            }

            if (calculatorModel.IsNewInput)
            {
                calculatorModel.DisplayText = string.Empty;
                calculatorModel.IsNewInput = false;
            }

            if (calculatorModel.DisplayText == "0")
            {
                calculatorModel.DisplayText = string.Empty;
            }

            calculatorModel.DisplayText = calculatorModel.DisplayText + digitString;
        }

        public void PressDecimalSeparator(CalculatorModel calculatorModel)
        {
            if (calculatorModel.DisplayText == "Ошибка") PressClear(calculatorModel);

            if (!calculatorModel.IsNewInput)
            {
                if (!calculatorModel.DisplayText.Contains(_decimalSeparator))
                {
                    calculatorModel.DisplayText += _decimalSeparator;
                }
            }
            else
            {
                calculatorModel.DisplayText = "0" + _decimalSeparator;
                calculatorModel.IsNewInput = false;
            }
        }

        public void PressBackspace(CalculatorModel calculatorModel)
        {
            if (calculatorModel.DisplayText == "Ошибка")
            {
                PressClear(calculatorModel);
                return;
            }

            if (calculatorModel.IsNewInput) return;

            int currentLength = calculatorModel.DisplayText.Length;

            if (currentLength <= 1 || (currentLength == 2 && calculatorModel.DisplayText.StartsWith("-")))
            {
                calculatorModel.DisplayText = "0";
                calculatorModel.IsNewInput = true;
                return;
            }

            calculatorModel.DisplayText = calculatorModel.DisplayText.Remove(currentLength - 1);

            if (calculatorModel.DisplayText.EndsWith(_decimalSeparator))
            {
                calculatorModel.DisplayText = calculatorModel.DisplayText.Substring(0, calculatorModel.DisplayText.Length - _decimalSeparator.Length);
            }

            if (string.IsNullOrWhiteSpace(calculatorModel.DisplayText) || calculatorModel.DisplayText.Equals("-"))
            {
                calculatorModel.DisplayText = "0";
                calculatorModel.IsNewInput = true;
            }
        }

        public void PressToggleSign(CalculatorModel calculatorModel)
        {
            if (calculatorModel.DisplayText == "Ошибка" || calculatorModel.DisplayText == "0") return;

            calculatorModel.DisplayText = calculatorModel.DisplayText.StartsWith("-")
                ? calculatorModel.DisplayText.Substring(1)
                : "-" + calculatorModel.DisplayText;

            calculatorModel.IsNewInput = false;
        }

        public void PressPercent(CalculatorModel calculatorModel)
        {
            if (calculatorModel.DisplayText == "Ошибка") return;

            double currentVal = GetDisplayValue(calculatorModel);

            currentVal = string.IsNullOrEmpty(calculatorModel.OperationCode)
                ? currentVal / 100.0
                : (calculatorModel.RegisterY * currentVal) / 100.0;

            SetDisplayValue(calculatorModel, currentVal);
            calculatorModel.IsNewInput = false;
        }

        public void PressSquareRoot(CalculatorModel calculatorModel)
        {
            if (calculatorModel.DisplayText == "Ошибка") return;

            double currentVal = GetDisplayValue(calculatorModel);
            if (currentVal >= 0)
            {
                SetDisplayValue(calculatorModel, Math.Sqrt(currentVal));
                calculatorModel.IsNewInput = true;
            }
        }

        public void PressClear(CalculatorModel calculatorModel)
        {
            calculatorModel.DisplayText = "0";
            calculatorModel.RegisterY = 0;
            calculatorModel.OperationCode = null;
            calculatorModel.LastOperationCode = null;
            calculatorModel.LastOperationValue = 0;
            calculatorModel.IsNewInput = true;
        }

        public void PressOperation(CalculatorModel calculatorModel, string operationCode)
        {
            if (calculatorModel.DisplayText == "Ошибка" || string.IsNullOrWhiteSpace(operationCode)) return;

            if (string.IsNullOrEmpty(calculatorModel.OperationCode))
            {
                if (!calculatorModel.IsNewInput)
                {
                    calculatorModel.RegisterY = GetDisplayValue(calculatorModel);
                }
            }
            else if (!calculatorModel.IsNewInput)
            {
                if (!CompleteOperation(calculatorModel, GetDisplayValue(calculatorModel))) return;
            }

            calculatorModel.OperationCode = operationCode;
            calculatorModel.IsNewInput = true;
        }

        public void PressEqual(CalculatorModel calculatorModel)
        {
            if (calculatorModel.DisplayText == "Ошибка") return;

            if (!string.IsNullOrEmpty(calculatorModel.OperationCode))
            {
                double rightValue = calculatorModel.IsNewInput ? calculatorModel.RegisterY : GetDisplayValue(calculatorModel);

                calculatorModel.LastOperationValue = rightValue;
                calculatorModel.LastOperationCode = calculatorModel.OperationCode;

                if (CompleteOperation(calculatorModel, rightValue))
                {
                    calculatorModel.OperationCode = null;
                    calculatorModel.IsNewInput = true;
                }
                return;
            }

            if (calculatorModel.IsRepeatedEqualEnabled && !string.IsNullOrEmpty(calculatorModel.LastOperationCode))
            {
                double leftValue = GetDisplayValue(calculatorModel);
                double? finalRes = PerformOperation(calculatorModel, leftValue, calculatorModel.LastOperationValue, calculatorModel.LastOperationCode);

                if (finalRes.HasValue)
                {
                    calculatorModel.RegisterY = finalRes.Value;
                    SetDisplayValue(calculatorModel, finalRes.Value);
                    calculatorModel.IsNewInput = true;
                }
            }
        }

        private bool CompleteOperation(CalculatorModel calculatorModel, double rightValue)
        {
            double? calculated = PerformOperation(calculatorModel, calculatorModel.RegisterY, rightValue, calculatorModel.OperationCode);

            if (calculated.HasValue)
            {
                calculatorModel.RegisterY = calculated.Value;
                SetDisplayValue(calculatorModel, calculated.Value);
                return true;
            }

            return false;
        }

        private double? PerformOperation(CalculatorModel calculatorModel, double leftValue, double rightValue, string operationCode)
        {
            if (operationCode == "/" && rightValue == 0 && calculatorModel.IsDivisionByZeroHandled)
            {
                calculatorModel.DisplayText = "Ошибка";
                calculatorModel.OperationCode = null;
                calculatorModel.LastOperationCode = null;
                calculatorModel.LastOperationValue = 0;
                calculatorModel.IsNewInput = true;
                return null;
            }

            switch (operationCode)
            {
                case "+": return leftValue + rightValue;
                case "-": return leftValue - rightValue;
                case "*": return leftValue * rightValue;
                case "/": return leftValue / rightValue;
                default: return rightValue;
            }
        }

        private double GetDisplayValue(CalculatorModel calculatorModel)
        {
            return double.TryParse(calculatorModel.DisplayText, out var parsed) ? parsed : 0;
        }

        private void SetDisplayValue(CalculatorModel calculatorModel, double value)
        {
            calculatorModel.DisplayText = value.ToString(CultureInfo.CurrentCulture);
        }
    }
}
