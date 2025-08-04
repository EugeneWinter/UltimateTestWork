namespace TerminalSolution.Classes.TW2Classes
{
    public class TW2Calculator26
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
            double u = array[0];
            double y = array[1];
            string original = $"Исходные числа: u = {u}, y = {y} \n";

            string modified = $"Ответ: ";
            modified += $"T = {Math.Sin(2 * u) / Math.Log(2 * y + u)}";
            return (original, modified);
        }
    }
}