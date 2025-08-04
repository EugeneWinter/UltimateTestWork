namespace TerminalSolution.Classes.TW2Classes
{
    public class TW2Calculator16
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
            double t = array[1];
            double r = array[2];
            string original = $"Исходные числа: y = {y}, t = {t}, r = {r}\n";

            string modified = $"Ответ: ";
            modified += $"W = {(4 * Math.Pow(t, 3) + Math.Log(r)) / (Math.Exp(y + r) + 7.2 * Math.Sin(r))}";
            return (original, modified);
        }
    }
}