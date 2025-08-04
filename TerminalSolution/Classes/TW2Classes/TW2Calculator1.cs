namespace TerminalSolution.Classes.TW2Classes
{
    public class TW2Calculator1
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
            double f = array[1];
            string original = $"Исходные числа: y = {y}, f = {f}\n";
            
            string modified = $"Ответ: ";
            modified += $"G = {Math.Exp(2 * y) + Math.Sin(f) / Math.Log10(3.8 * Convert.ToDouble(y) + f)}";
            return (original, modified);
        }
    }
}