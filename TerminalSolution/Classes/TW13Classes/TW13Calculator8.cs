using System.Text.RegularExpressions;

namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator8()
    {
        private int[] array = new int[9];
        Regex regex = new(@"[0-7]*$");

        public int[] InputArray()
        {
            Console.WriteLine($"Введите {array.Length} восьмеричных двузначных чисел через пробел:");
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
                else if (regex.IsMatch(array[i].ToString()))
                {
                    throw new Exception($"Ошибка '{array[i]}' не восьмеричное число");
                }
            }
            return array;
        }
        public int[] DoArray(int[] array)
        {
            int[] Num2 = array.Select(b => Convert.ToInt32(Convert.ToString(b), 8)).ToArray();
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