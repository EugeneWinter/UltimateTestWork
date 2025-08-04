namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator10
    {
        public int[] array1 = new int[7];
        public int[] array2 = new int[9];

        public (int[], int[]) InputArray()
        {
            Console.WriteLine($"Введите {array1.Length + array2.Length} двузначных чисел через пробел:");
            string input = Console.ReadLine();

            if (input == null)
            {
                throw new Exception("Ошибка: ввод не был получен.");
            }

            string[] inputValues = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (inputValues.Length != array1.Length + array2.Length)
            {
                throw new Exception($"Ошибка: требуется ввести {array1.Length + array2.Length} чисел. Вы ввели {inputValues.Length}.");
            }

            for (int i = 0; i < array1.Length; i++)
            {
                if (!int.TryParse(inputValues[i], out array1[i]))
                {
                    throw new Exception($"Ошибка: '{inputValues[i]}' не является целым числом.");
                }
            }
            for (int i = 0; i < array2.Length; i++)
            {
                if (!int.TryParse(inputValues[i + array1.Length], out array1[i]))
                {
                    throw new Exception($"Ошибка: '{inputValues[i]}' не является целым числом.");
                }
            }
            return (array1, array2);
        }
        public int[] DoArray(int[] array1, int[] array2)
        {
            int[] array3 = new int[array1.Length + array2.Length];
            for (int i = 0; i < array1.Length; i++)
            {
                array3[i] = array1[i];
            }
            for (int i = array1.Length; i < array3.Length; i++)
            {
                array3[i] = array2[i - array1.Length];
            }
            return array3;
        }
        public (string Original, string Modified) CalculateA(int[] array1, int[] array2)
        {
            string original = "Исходные массивы:\n";
            original += $"{string.Join(", ", array1)}\n";
            original += $"{string.Join(", ", array2)}";

            string modified = "Полученный массив:\n";
            modified += string.Join(", ", DoArray(array1, array2));

            return (original, modified);
        }
    }
}