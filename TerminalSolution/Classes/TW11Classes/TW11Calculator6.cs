namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator6
    {
        public int[] CalculateA(string input, int size)
        {
            var values = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                             .Select(int.Parse)
                             .ToArray();
            if (values.Length != size) throw new Exception($"Требуется {size} чисел");
            return values;
        }
        public (int maxIdx, int minIdx) CalculatorB(int[] array)
        {
            return (Array.IndexOf(array, array.Max()), Array.IndexOf(array, array.Min()));
        }
    }
}