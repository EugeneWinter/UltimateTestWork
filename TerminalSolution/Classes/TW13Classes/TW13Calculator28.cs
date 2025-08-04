namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator28
    {
        private double[] array;

        public TW13Calculator28()
        {
            array = new double[11];
        }
        public double[] InputArray()
        {
            Console.WriteLine($"Введите {array.Length} вещественных чисел через пробел(первое число массива будет взято как число R):");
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
                if (!double.TryParse(inputValues[i], out array[i]))
                {
                    throw new Exception($"'{inputValues[i]}' не является вещественным числом.");
                }
            }
            return array;
        }
        private (double, int) DoArray(double[] array)
        {
            double R = array[0];
            double notSimilar = array.Min();
            int notClosestIndex = 0;
            for (int i = 1; i < array.Length; i++)
            {
                if (Math.Abs(array[i] - R) > Math.Abs(notSimilar - R))
                {
                    notSimilar = array[i];
                    notClosestIndex = i;
                }
            }
            return (notSimilar, notClosestIndex - 1);
        }
        public (string Original, string Modified) CalculateA(double[] arr)
        {
            double[] array = arr[1..11];
            string original = $"Число R = {arr[0]}\n" +
                "Исходный массив:\n";
            original += string.Join(", ", array);

            string modified = $"Значение:{DoArray(arr).Item1}\nИндекс:{DoArray(arr).Item2}";
            return (original, modified);
        }
    }
}