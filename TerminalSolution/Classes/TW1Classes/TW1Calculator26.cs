using System.Text;

namespace TerminalSolution.Classes.TW1Classes
{
    public class TW1Calculator26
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
            double p = array[0];
            string original = $"Исходные числа: y = {p}, f = {p}\n";

            string modified = $"Ответ: ";
            modified += $"Z = {Math.Sin(Math.Pow(Math.Pow(p, 2) + 0.4, 3))}";
            return (original, modified);
        }
    }
}