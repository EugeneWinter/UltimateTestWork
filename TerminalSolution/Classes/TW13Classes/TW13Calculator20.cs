namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator20(int size)
    {
        private int[] array = new int[size];

        public int[] InputArray()
        {
            Console.WriteLine($"Введите {array.Length} целых чисел через пробел:");
            string input = Console.ReadLine();

            if (input == null)
            {
                throw new Exception("Ошибка: ввод не был получен.");
            }

            string[] inputValues = input.Split([' '], StringSplitOptions.RemoveEmptyEntries);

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

        public string Calculate(int[] array)
        {
            int countOfSwaps = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] % 3 == 0)
                {
                    countOfSwaps++;
                    array[i] = 0;
                }
            }
            return $"Полученный массив: {string.Join(", ", array)}\n" +
                   $"Количество замен: {countOfSwaps}";
        }
    }
}