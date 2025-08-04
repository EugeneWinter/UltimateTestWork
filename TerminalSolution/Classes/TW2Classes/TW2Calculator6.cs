namespace TerminalSolution.Classes.TW2Classes
{
    public class TW2Calculator6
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
            double i = array[1];
            string original = $"Исходные числа: y = {y}, i = {i}\n";

            string modified = $"Ответ: ";
            modified += $"L = {0.81 * Math.Cos(i) / (Math.Log(y) + 2 * Math.Pow(i, 3))}";
            return (original, modified);
        }
    }
}