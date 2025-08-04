namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator16(int size)
    {
        private double[] array = new double[size];

        public double[] InputArray()
        {
            Console.WriteLine($"Введите {array.Length} вещественных чисел через пробел:");
            string input = Console.ReadLine();

            if (input == null)
            {
                throw new Exception("Ошибка: ввод не был получен.");
            }

            string[] inputValues = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (inputValues.Length != array.Length)
            {
                throw new Exception($"Ошибка: требуется ввести {array.Length} чисел. Вы ввели {inputValues.Length}.");
            }

            for (int i = 0; i < array.Length; i++)
            {
                if (!double.TryParse(inputValues[i], out array[i]))
                {
                    throw new Exception($"Ошибка: '{inputValues[i]}' не является числом.");
                }
            }
            return array;
        }

        public string Calculate(double[] array)
        {
            int indexMax = Array.IndexOf(array, array.Max());
            int indexMin = Array.IndexOf(array, array.Min());

            int count = Math.Abs(indexMax - indexMin) - 1;
            return $"Количество элементов между минимальным и максимальным: {count}";
        }
    }
}