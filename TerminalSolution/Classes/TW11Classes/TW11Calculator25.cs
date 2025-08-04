namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator25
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
            int sumPos = array.Where(x => x > 0).Sum();
            var diff = array.Select(x => x - sumPos).ToArray();
            return $"Новый массив: {string.Join(" ", diff)}";
        }
    }
}