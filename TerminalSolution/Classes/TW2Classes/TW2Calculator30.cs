namespace TerminalSolution.Classes.TW2Classes
{
    public class TW2Calculator30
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
            double p = array[0];
            string original = $"Исходные числа: y = {y}, p = {p}\n";

            string modified = $"Ответ: ";
            modified += $"N = {(3 * Math.Pow(y, 2) + Math.Sqrt(y + 1)) / (Math.Log(p + y) + Math.Exp(p))}";
            return (original, modified);
        }
    }
}