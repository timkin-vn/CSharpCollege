using System;
namespace project4.calc.Models

{
    public class CalculatorModel
    {
        public string DisplayText { get; internal set; } = "0";

        public double RegisterX => double.TryParse(DisplayText, out var parsedValue) ? parsedValue : 0;

        internal double RegisterY { get; set; }
        internal string OperationCode { get; set; }
        internal bool IsNewInput { get; set; } = true;
        internal double LastOperationValue { get; set; }
        internal string LastOperationCode { get; set; }
        internal bool IsRepeatedEqualEnabled { get; set; } = true; 
        internal bool IsDivisionByZeroHandled { get; set; } = true; 
    }
}
