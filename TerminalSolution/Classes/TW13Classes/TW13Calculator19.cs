namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator19(int size)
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
            int count = 0;
            foreach (int number in array)
            {
                if (number < 0)
                {
                    break;
                }
                count++;
            }
            return $"Количество элементов до первого отрицательного: {count}";
        }
    }
}