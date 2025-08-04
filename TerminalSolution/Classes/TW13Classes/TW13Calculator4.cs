using System;
using System.Text.RegularExpressions;

namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator4
    {
        Regex regex = new(@"^[1][0-1]*[.][0-1]*$");
        public double InputNumber()
        {
            Console.WriteLine($"Введите дробное двоичное число:");
            double input = Convert.ToDouble(Console.ReadLine());

            if (input == null)
            {
                throw new Exception("Ошибка: ввод не был получен.");
            }
            else if (regex.IsMatch(input.ToString()))
            {
                throw new Exception($"Ошибка '{input}' не дробное двоичное число");
            }
            return input;
        }

        public double ConvertBinaryToDecimal(double input)
        {
            string[] parts = input.ToString().Split('.');
            string intPart = parts[0];
            string fractPart = parts.Length > 1 ? parts[1] : "0";

            double decimalValue = 0;

            for (int i = 0; i < intPart.Length; i++)
            {
                if (intPart[intPart.Length - 1 - i] == '1')
                {
                    decimalValue += Math.Pow(2, i);
                }
            }
            for (int i = 0; i < fractPart.Length; i++)
            {
                if (fractPart[i] == '1')
                {
                    decimalValue += Math.Pow(2, -(i + 1));
                }
            }
            return decimalValue;
        }
        public (string Original, string Modified) CalculateA(double input)
        {
            string original = "Двоичное число:\n";
            original += input;

            string modified = "Десятичное число:\n";
            modified += ConvertBinaryToDecimal(input);

            return (original, modified);
        }
    }
}