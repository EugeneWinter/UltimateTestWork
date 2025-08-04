namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator11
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
            int count = array.Count(x => x > 0 && x % 2 == 0);
            int sum = array.Where(x => x > 0 && x % 2 == 0).Sum();
            return $"Количество: {count}\nСумма: {sum}";
        }
    }
}