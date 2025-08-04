namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator8
    {
        public double[] CalculateA(string input, int size)
        {
            var values = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                             .Select(double.Parse)
                             .ToArray();
            if (values.Length != size) throw new Exception($"Требуется {size} чисел");
            return values;
        }
        public (int maxIdx, int minIdx) CalculatorB(double[] array)
        {
            return (Array.IndexOf(array, array.Max()), Array.IndexOf(array, array.Min()));
        }
    }
}