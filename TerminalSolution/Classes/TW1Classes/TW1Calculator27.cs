using System.Text;

namespace TerminalSolution.Classes.TW1Classes
{
    public class TW1Calculator27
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
            double x = array[1];
            double v = array[2];
            string original = $"Исходные числа: y = {y}, x = {x}, v = {v}\n";

            string modified = $"Ответ: ";
            modified += $"W = {1.03 * v + Math.Exp(2 * y) + Math.Tan(Math.Abs(x))}";
            return (original, modified);
        }
    }
}