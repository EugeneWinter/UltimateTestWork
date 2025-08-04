using System.Text;

namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator21
    {
        private int[] array;

        public TW13Calculator21()
        {
            array = new int[10];
            InputArray();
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

        private List<int> DoArray(int[] arr)
        {
            List<int> indexes = new List<int>();
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > arr[i + 1])
                {
                    indexes.Add(i);
                }
            }
            return indexes;
        }

        public (string Original, string Modified) CalculateA(int[] array)
        {
            string original = "Массив:\n";
            original += string.Join(", ", array);

            string modified = "Индексы:\n";
            modified += string.Join(", ", DoArray(array));

            return (original, modified);
        }
    }
}