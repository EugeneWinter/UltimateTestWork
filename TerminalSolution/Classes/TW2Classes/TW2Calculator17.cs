namespace TerminalSolution.Classes.TW2Classes
{
    public class TW2Calculator17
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
            double n = array[1];
            string original = $"Исходные числа: y = {y}, n = {n}\n";

            string modified = $"Ответ: ";
            modified += $"H = {(Math.Pow(y, 2) - 0.8 * y + Math.Sqrt(y)) / (23.1 * Math.Pow(n, 2) + Math.Cos(n))}";
            return (original, modified);
        }
    }
}