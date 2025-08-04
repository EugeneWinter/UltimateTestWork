namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator28
    {
        public int[] InputArray(string input, int size)
        {
            var values = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                             .Select(int.Parse)
                             .ToArray();
            if (values.Length != size) throw new Exception($"Требуется {size} чисел");
            return values;
        }
        public string Calculate(int[] array)
        {
            double avgPos = array.Where(x => x > 0).Average();
            var filtered = array.Where(x => Math.Abs(x) > avgPos);
            return $"Количество: {filtered.Count()}\nСумма: {filtered.Sum()}";
        }
    }

}