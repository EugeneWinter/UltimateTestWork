namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator12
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
            Array.Sort(array);
            Array.Reverse(array);
            return $"Отсортированный: {string.Join(" ", array)}\nСумма мин/макс: {array.Min() + array.Max()}";
        }
    }
}