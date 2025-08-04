namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator24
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
            double last = array[^1];
            int count = array.Count(x => x < last);
            double sum = array.Where(x => x < last).Sum();
            return $"Количество: {count}\nСумма: {sum}";
        }
    }
}