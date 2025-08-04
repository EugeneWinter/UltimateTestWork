namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator21
    {
        public double[] InputArray(string input, int size)
        {
            var values = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                             .Select(double.Parse)
                             .ToArray();
            if (values.Length != size) throw new Exception($"Требуется {size} чисел");
            return values;
        }
        public string Calculate(double[] array)
        {
            int minIdx = Array.IndexOf(array, array.Min());
            array[minIdx] *= 3;
            (array[minIdx], array[^1]) = (array[^1], array[minIdx]);
            return $"Новый массив: {string.Join(" ", array)}";
        }
    }
}