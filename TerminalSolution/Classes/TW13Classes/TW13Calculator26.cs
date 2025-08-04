using System.Text.RegularExpressions;

namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator26
    {
        private int[] array;
        Regex regex = new(@"^[1][0-1]*$");

        public TW13Calculator26()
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
        private int[] DoArray(int[] array)
        {
            int decimalNumber = 0;
            for (int i = 0; i < array.Length; i++)
            {
                decimalNumber = Convert.ToInt32(Convert.ToString(array[i]), 2);
                decimalNumber += 10;
                array[i] = Convert.ToInt32(Convert.ToString(decimalNumber, 2));
            }
            return array;
        }
        public (string Original, string Modified) CalculateA(int[] array)
        {
            string original = "Исходный массив:\n";
            original += string.Join(", ", array);

            string modified = "Полученный массив:\n";
            modified += string.Join(", ", DoArray(array));
            return (original, modified);
        }
    }
}