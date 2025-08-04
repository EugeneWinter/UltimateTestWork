namespace TerminalSolution.Classes.TW2Classes
{
    public class TW2Calculator25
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
            double c = array[0];
            double t = array[1];
            string original = $"Исходные числа: c = {c}, t = {t}\n";

            string modified = $"Ответ: ";
            modified += $"L = {Math.Pow(Math.Cos(c), 2) + (3 * Math.Pow(t, 2) + 4) / Math.Sqrt(c + t)}";
            return (original, modified);
        }
    }
}