using System.Text.RegularExpressions;

namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator5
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

        public string ConvertBinaryToOctal(double input)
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

            string octalIntegerPart = Convert.ToString(integerPart, 8);

            string octalFractionalPart = "";
            int count = 0;

            while (fractionalPart > 0 && count < 10)
            {
                fractionalPart *= 8;
                int octalDigit = (int)fractionalPart;
                octalFractionalPart += octalDigit.ToString();
                fractionalPart -= octalDigit;
                count++;
            }

            return octalFractionalPart + (octalFractionalPart.Length > 0 ? "." + octalFractionalPart : "");
        }
        public (string Original, string Modified) CalculateA(double input)
        {
            string original = "Двоичное число:\n";
            original += input;

            string modified = "Восьмеричное число:\n";
            modified += ConvertBinaryToOctal(input);

            return (original, modified);
        }
    }
}