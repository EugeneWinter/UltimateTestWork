namespace TerminalSolution.Classes.TW2Classes
{
    public class TW2Calculator14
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
            double h = array[1];
            string original = $"Исходные числа: y = {y}, h = {h}\n";

            string modified = $"Ответ: ";
            modified += $"P = {(Math.Exp(y + 2.5) + 7.1 * Math.Pow(h, 3)) / Math.Log(Math.Sqrt(y + 0.04 * h))}";
            return (original, modified);
        }
    }
}