namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator18(int size)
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
            return $"Границы элементов массива: от {array.Min()} до {array.Max()}";
        }
    }
}