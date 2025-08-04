using System.Text.RegularExpressions;

namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator3
    {
        Regex regex = new(@"^[1][0-1]*$");

        public int InputNumber()
        {
            Console.WriteLine($"Введите двоичное число:");
            int input = Convert.ToInt16(Console.ReadLine());

            if (input == null)
            {
                throw new Exception("Ошибка: ввод не был получен.");
            }
            else if (regex.IsMatch(input.ToString()))
            {
                    throw new Exception($"Ошибка '{input}' не двоичное число");
            }
            return input;
        }
        private string DoArray(int input)
        {
            long decimalNumber = Convert.ToInt64(Convert.ToString(input), 2);
            string hexValue = Convert.ToString(decimalNumber, 16);
            return hexValue;
        }

        public (string Original, string Modified) CalculateA(int input)
        {
            string original = "Число:\n";
            original += input;

            string modified = "Индексы:\n";
            modified += DoArray(input);

            return (original, modified);
        }
    }
}