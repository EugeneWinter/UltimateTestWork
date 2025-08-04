namespace TerminalSolution.Classes.TW1Classes
{
    public class TW1Calculator5
    {
        double[] array = new double[1];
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
            double x = array[0];
            string original = $"Исходные числа: x = {x}\n";

            string modified = $"Ответ: ";
            modified += $"L = {1.51 * Math.Cos(Math.Pow(x, 2)) + 2 * Math.Pow(x, 3)}";
            return (original, modified);
        }
    }
}