using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator23
    {
        private int[] array;
        Regex regex = new(@"^[1][0-1]*$");
        public TW13Calculator23()
        {
            array = new int[10];
        }
        public int[] InputArray()
        {
            Console.WriteLine($"Введите {array.Length} двоичных чисел через пробел:");
            string input = Console.ReadLine();

            if (input == null)
            {
                throw new Exception("Ошибка: ввод не был получен.");
            }

            string[] inputValues = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (inputValues.Length != array.Length)
            {
                throw new Exception($"Ошибка: требуется ввести {array.Length} чисел. Вы ввели {inputValues.Length}.");
            }

            for (int i = 0; i < array.Length; i++)
            {
                if (!int.TryParse(inputValues[i], out array[i]))
                {
                    throw new Exception($"Ошибка: '{inputValues[i]}' не является целым числом.");
                }
                else if (regex.IsMatch(array[i].ToString()))
                {
                    throw new Exception($"Ошибка '{array[i]}' не двоичное число");
                }
            }
            return array;
        }
        private int DoArray(int[] array)
        {
            int indexMax = Array.IndexOf(array, array.Max());
            int indexMin = Array.IndexOf(array, array.Min());

            int count = Math.Abs(indexMax - indexMin) - 1;
            return count;
        }
        public (string Original, string Modified) CalculateA(int[] array)
        {
            string original = "Исходная матрица:\n";
            original += string.Join(", ", array);

            string modified = "Количество элементов между максимальным и минимальным\n";
            modified += string.Join(", ", DoArray(array));

            return (original, modified);
        }
    }
}