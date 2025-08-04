namespace TerminalSolution.Classes.TW2Classes
{
    public class TW2Calculator8
    {
        double[] array = new double[2];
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
            double t = array[1];
            string original = $"Исходные числа: y = {y}, t = {t}\n";

            string modified = $"Ответ: ";
            modified += $"T = {2.37 * Math.Sin(t + 1) / Math.Sqrt(4 * Math.Pow(y, 2) - 0.1 * y + 5)}";
            return (original, modified);
        }
    }
}