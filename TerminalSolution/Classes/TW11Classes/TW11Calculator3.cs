namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator3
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
            int count = array.Count(x => Math.Abs(x) > avg);
            return $"Элементов > среднего: {count}\nСреднее: {avg:F2}";
        }
    }
}