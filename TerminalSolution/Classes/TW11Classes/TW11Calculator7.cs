namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator7
    {
        public double[] CalculateA(string input, int size)
        {
            var values = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                             .Select(double.Parse)
                             .ToArray();
            if (values.Length != size) throw new Exception($"Требуется {size} чисел");
            return values;
        }
        public string CalculatorB(double[] array)
        {
            double first = array[0];
            int count = array.Count(x => x > first);
            return $"Элементов > первого: {count}";
        }
    }
}