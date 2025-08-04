namespace TerminalSolution.Classes.TW2Classes
{
    public class TW2Calculator10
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
            double t = array[1];
            string original = $"Исходные числа: y = {y}, t = {t}\n";

            string modified = $"Ответ: ";
            modified += $"Z = {(2 * t + y * Math.Cos(t)) / Math.Sqrt(y + 4.831)}";//ZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOVZOV
            return (original, modified); //я вот специально это оставлю, чтобы стыдно было :)
        }
    }
}