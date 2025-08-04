using System.Text;

namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator22
    {
        private int[] array;

        public TW13Calculator22()
        {
            array = new int[10];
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
        private string DoArray(int[] arr)
        {
            int index = -1;
            for (int i = arr.Length - 1; i > 0; i++)
            {
                if (arr[i + 1] > arr[i] && arr[i] > arr[i - 1])
                {
                    index = i;
                }
            }
            if (index > 0)
            {
                return $"Индекс: {index}";
            }
            else return "Таких нет";
        }
        public (string Original, string Modified) CalculateA(int[] array)
        {
            string original = "Исходный массив:\n";
            original += string.Join(", ", array);

            string modified = string.Join(", ", DoArray(array));

            return (original, modified);
        }
    }
}