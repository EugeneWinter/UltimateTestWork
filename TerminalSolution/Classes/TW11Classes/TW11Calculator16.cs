namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator16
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
            int maxIdx = Array.IndexOf(array, array.Max());
            int minIdx = Array.IndexOf(array, array.Min());
            int count = Math.Abs(maxIdx - minIdx) - 1;
            return $"Количество между: {count}";
        }
    }
}