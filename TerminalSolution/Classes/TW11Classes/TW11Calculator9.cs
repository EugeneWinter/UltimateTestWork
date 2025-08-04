namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator9
    {
        public int[] CalculateA(string input, int size)
        {
            var values = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                             .Select(int.Parse)
                             .ToArray();
            if (values.Length != size) throw new Exception($"Требуется {size} чисел");
            return values;
        }
        public string CalculatorB(int[] array)
        {
            double avg = array.Average();
            var diff = array.Select(x => x - avg).ToArray();
            return $"Разности: {string.Join(" ", diff)}";
        }
    }
}