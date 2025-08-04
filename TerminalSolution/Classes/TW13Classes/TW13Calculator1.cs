using System.Text.RegularExpressions;

namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator1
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
        public (string Original, string Modified) CalculateA(int input)
        {
            string original = "Двоичное число:\n";
            original += input;

            string modified = "Десятичное число:\n";
            modified += Convert.ToInt16(Convert.ToString(input), 2);

            return (original, modified);
        }
    }
}