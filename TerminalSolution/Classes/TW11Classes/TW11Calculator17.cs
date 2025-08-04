namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator17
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
            int neg = array.Count(x => x < 0);
            int zero = array.Count(x => x == 0);
            int posProd = array.Where(x => x > 0).Aggregate(1, (a, b) => a * b);
            return $"Отрицательных: {neg}\nНулевых: {zero}\nПроизведение положительных: {posProd}";
        }
    }
}