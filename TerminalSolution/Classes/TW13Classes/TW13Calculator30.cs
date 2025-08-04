using System;
using System.Text;

namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator30
    {
        private int[] array;

        public TW13Calculator30()
        {
            array = new int[3];
        }
        public int[] InputArray()
        {
            Console.WriteLine($"Введите {array.Length} целых чисел через пробел:");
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
            }
            return array;
        }
        private int[] DoArray(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = Convert.ToInt32(Convert.ToString(arr[i], 2));
            }
            return arr;
        }
        public (string Original, string Modified) CalculateA(int[] array)
        {
            string original = "Исходный массив:\n";
            original += string.Join(", ", array);

            string modified = "полученный массив:\n";
            modified += string.Join(", ", DoArray(array));
            return (original, modified);
        }
    }
}