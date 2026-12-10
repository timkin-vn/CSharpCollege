using Calculator.Business.Models;
using System;
using System.Globalization;

namespace Calculator.Business.Services
{
    public class CalculatorService
    {
        private static readonly CultureInfo Format = CultureInfo.InvariantCulture;

        public string Display(CalculatorModel model)
        {
            return model.Error ?? model.Entry ?? model.RegisterX.ToString(Format);
        }

        public void PressDigit(CalculatorModel model, string digit)
        {
            if (model.Error != null) PressClear(model);
            if (digit == ",") digit = ".";
            if (digit != "." && (string.IsNullOrEmpty(digit) || digit.Length != 1 || digit[0] < '0' || digit[0] > '9'))
            {
                Fail(model, "Некорректный ввод");
                return;
            }

            var entry = model.ReplaceEntry ? "0" : model.Entry ?? "0";
            if (digit == "." && entry.Contains(".")) return;
            SetEntry(model, entry == "0" && digit != "." ? digit : entry + digit);
        }

        public void PressClear(CalculatorModel model)
        {
            model.RegisterX = model.RegisterY = 0;
            model.OperationCode = model.Entry = model.Error = null;
        }

        public void PressMoveXToY(CalculatorModel model)
        {
            if (model.Error != null) return;
            model.RegisterY = model.RegisterX;
            model.Entry = null;
        }

        public void PressOperation(CalculatorModel model, string operationCode)
        {
            if (model.Error != null) return;
            if (operationCode == "=")
            {
                PressEqual(model);
                return;
            }

            if (model.Entry != null) PressEqual(model);
            if (model.Error != null) return;
            PressMoveXToY(model);
            model.OperationCode = operationCode;
        }

        public void PressEqual(CalculatorModel model)
        {
            if (model.Error != null) return;
            var left = model.RegisterY;
            var right = model.RegisterX;
            switch (model.OperationCode)
            {
                case "+": SetResult(model, left + right); break;
                case "-": SetResult(model, left - right); break;
                case "*": SetResult(model, left * right); break;
                case "/":
                    if (right == 0) Fail(model, "Деление на ноль");
                    else SetResult(model, left / right);
                    break;
            }
            model.OperationCode = model.Entry = null;
        }

        public void PressUnary(CalculatorModel model, string operation)
        {
            if (model.Error != null) return;
            var value = model.RegisterX;
            switch (operation)
            {
                case "⌫":
                    if (model.Entry == null || model.ReplaceEntry) return;
                    var remaining = model.Entry.Substring(0, model.Entry.Length - 1);
                    SetEntry(model, remaining == "" || remaining == "-" ? "0" : remaining);
                    break;
                case "±":
                    if (model.Entry == null || model.ReplaceEntry) SetResult(model, -value);
                    else SetEntry(model, model.Entry.StartsWith("-") ? model.Entry.Substring(1) : "-" + model.Entry);
                    break;
                case "√":
                    if (value < 0) Fail(model, "Корень из отрицательного числа");
                    else SetResult(model, Math.Sqrt(value));
                    break;
                case "x²": SetResult(model, value * value); break;
                case "1/x":
                    if (value == 0) Fail(model, "Деление на ноль");
                    else SetResult(model, 1 / value);
                    break;
                case "%":
                    var fraction = value / 100;
                    SetResult(model, model.OperationCode == "+" || model.OperationCode == "-"
                        ? model.RegisterY * fraction : fraction);
                    break;
            }
        }

        private static void SetEntry(CalculatorModel model, string entry)
        {
            double value;
            if (!double.TryParse(entry, NumberStyles.Float, Format, out value))
            {
                Fail(model, "Некорректный ввод");
                return;
            }
            SetResult(model, value);
            if (model.Error == null)
            {
                model.Entry = entry;
                model.ReplaceEntry = false;
            }
        }

        private static void SetResult(CalculatorModel model, double value)
        {
            if (double.IsInfinity(value) || double.IsNaN(value)) Fail(model, "Число вне диапазона");
            else
            {
                model.RegisterX = value;
                model.ReplaceEntry = true;
                model.Entry = model.OperationCode == null ? null : value.ToString("G17", Format);
            }
        }

        private static void Fail(CalculatorModel model, string message)
        {
            model.Entry = model.OperationCode = null;
            model.Error = message;
        }
    }
}
