namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator1
    {
        public int[] CalculateA(string input, int size)
        {
            var values = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                             .Select(int.Parse)
                             .ToArray();
            if (values.Length != size) throw new Exception($"Требуется {size} чисел");
            return values;
        }
        public string CalculateB(int[] array)
        {
            int evenCount = array.Count(x => x % 2 == 0);
            return $"Четных элементов: {evenCount}\nМассив: {string.Join(" ", array)}";
        }
    }
}