namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator15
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
            Array.Sort(array, 0, 7);
            Array.Sort(array, 7, 7);
            Array.Reverse(array, 7, 7);
            return $"Новый массив: {string.Join(" ", array)}";
        }
    }
}