namespace TerminalSolution.Classes.TW2Classes
{
    public class TW2Calculator5
    {
        double[] array = new double[3];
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
            double a = array[1];
            double t = array[2];
            string original = $"Исходные числа: y = {y}, a = {a}, t = {t}\n";

            string modified = $"Ответ: ";
            modified += $"D = {(7.8 * Math.Pow(a, 2) + 3.52 * t) / (Math.Log(a + 2 * y) + Math.Exp(y))}";
            return (original, modified);
        }
    }
}