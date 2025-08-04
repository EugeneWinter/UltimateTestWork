namespace TerminalSolution.Classes.TW2Classes
{
    public class TW2Calculator20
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
            double l = array[2];
            string original = $"Исходные числа: y = {y}, t = {t}, l = {l}\n";

            string modified = $"Ответ: ";
            modified += $"K = {(2 * Math.Pow(t, 2) + 3 * l + 7.2) / (Math.Log(y) + Math.Exp(2 * t))}";
            return (original, modified);
        }
    }
}