namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator9
    {
        public int[] array = new int[7];

        public int[] InputArray()
        {
            Console.WriteLine($"Введите {array.Length} двузначных чисел через пробел:");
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
                else if (array[i] > 100)
                {
                    throw new Exception($"Ошибка: '{inputValues[i]}' не является двузначным числом.");
                }
            }
            return array;
        }
        public int[] DoArray(int[] array)
        {
            int[] Num2 = new int[array.Length];

            for (int i = 0; i < array.Length; i++)
            {
                Num2[i] = (array[i] - array[i] % 10) / 10;
            }
            return Num2;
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