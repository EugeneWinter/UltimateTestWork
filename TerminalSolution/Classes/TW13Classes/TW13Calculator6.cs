using System.Text.RegularExpressions;

namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator6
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

        public string ConvertBinaryToHex(double input)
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
            long integerPart = (long)decimalValue;
            double fractionalPart = decimalValue - integerPart;

            string hexIntegerPart = Convert.ToString(integerPart, 16).ToUpper();

            string hexFractionalPart = "";
            int count = 0;

            while (fractionalPart > 0 && count < 10)
            {
                fractionalPart *= 16;
                int hexDigit = (int)fractionalPart;
                hexFractionalPart += hexDigit.ToString("X");
                fractionalPart -= hexDigit;
                count++;
            }
            return hexIntegerPart + (hexFractionalPart.Length > 0 ? "." + hexFractionalPart : "");
        }
        public (string Original, string Modified) CalculateA(double input)
        {
            string original = "Двоичное число:\n";
            original += input;

            string modified = "Шестнадцатиричное число:\n";
            modified += ConvertBinaryToHex(input);

            return (original, modified);
        }
    }
}