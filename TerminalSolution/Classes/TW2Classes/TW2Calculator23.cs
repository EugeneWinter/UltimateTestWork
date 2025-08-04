namespace TerminalSolution.Classes.TW2Classes
{
    public class TW2Calculator23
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
            double d = array[1];
            string original = $"Исходные числа: y = {y}, d = {d}\n";

            string modified = $"Ответ: ";
            modified += $"R = {(Math.Pow(Math.Sin(y), 2) + 0.3 * d) / Math.Exp(y) + Math.Log(d)}";
            return (original, modified);
        }
    }
}