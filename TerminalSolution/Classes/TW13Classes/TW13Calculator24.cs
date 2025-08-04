using System.Text;
using System.Text.RegularExpressions;

namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator24
    {
        private int[] array;
        Regex regex = new(@"^[1][0-1]*$");

        public TW13Calculator24()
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
        private int[] DoArray(int[] arr)
        {
            int[] array = new int[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                if (i == arr.Length - 1)
                {
                    array[0] = arr[arr.Length - 1];
                }
                else
                {
                    array[i + 1] = arr[i];
                }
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