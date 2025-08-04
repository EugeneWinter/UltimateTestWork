namespace TerminalSolution.Classes.TW2Classes
{
    public class TW2Calculator21
    {
        double[] array = new double[4];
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
            double k = array[0];
            double p = array[1];
            double x = array[2];
            double d = array[3];
            string original = $"Исходные числа: k = {k}, p = {p}, x = {x}, d = {d}\n";

            string modified = $"Ответ: ";
            modified += $"Q = {Math.Sqrt(k + 2.6 * p * Math.Sin(k)) / (x - Math.Pow(d, 3))}";
            return (original, modified);
        }
    }
}