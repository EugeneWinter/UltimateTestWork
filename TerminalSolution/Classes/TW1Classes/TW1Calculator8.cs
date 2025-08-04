namespace TerminalSolution.Classes.TW1Classes
{
    public class TW1Calculator8
    {
        double[] array = new double[1];
        public double[] InputArray(string input)
        {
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
                if (!double.TryParse(inputValues[i], out array[i]))
                {
                    throw new Exception($"Ошибка: '{inputValues[i]}' не является вещественным числом.");
                }
            }
            return array;
        }
        public (string Original, string Modified) CalculateA(double[] array)
        {
            double y = array[0];
            string original = $"Исходные числа: y = {y}\n";

            string modified = $"Ответ: ";
            modified += $"T = {Math.Sqrt(Math.Abs(6 * Math.Pow(y, 2) - 0.1 * y + 4))}";
            return (original, modified);
        }
    }
}