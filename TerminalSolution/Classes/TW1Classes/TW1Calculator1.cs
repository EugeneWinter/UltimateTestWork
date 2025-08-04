namespace TerminalSolution.Classes.TW1Classes
{
    public class TW1Calculator1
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
            double t = array[0];
            double l = array[1];
            string original = $"Исходные числа: t = {t}, l = {l}\n";
            
            string modified = $"Ответ: ";
            modified += $"R = {3 * Math.Pow(t, 2) + 3 * Math.Pow(l, 5) + 4.9}";
            return (original, modified);
        }
    }
}