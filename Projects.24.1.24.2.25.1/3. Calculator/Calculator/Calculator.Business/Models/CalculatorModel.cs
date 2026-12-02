using System.Collections.Generic;

namespace Calculator.Business.Models
{
    public class CalculatorModel
    {
        public double RegisterX { get; internal set; }

        public double RegisterY { get; internal set; }

        public string OperationCode { get; internal set; }

        internal bool IsLastDigitPressed { get; set; }

        // Новые свойства для дробного ввода, выражения и истории
        public string InputBuffer { get; internal set; } = "0";

        public string ExpressionText { get; internal set; } = "";

        public string ErrorMessage { get; internal set; } = null;

        public List<string> History { get; } = new List<string>();
    }
}
