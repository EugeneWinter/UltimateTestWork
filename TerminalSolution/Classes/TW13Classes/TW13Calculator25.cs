using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator25
    {
        private int[] array;
        Regex regex = new(@"^[1][0-1]*$");

        public TW13Calculator25()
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
            for (int i = 0; i < array.Length - 1; i++)
            {
                if (i == 0)
                {
                    array[array.Length - 1] = arr[i];
                }
                else array[i] = arr[i + 1];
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