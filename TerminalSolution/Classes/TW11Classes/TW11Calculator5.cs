namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator5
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
            int maxIdx = Array.IndexOf(array, array.Max());
            int minIdx = Array.IndexOf(array, array.Min());
            (array[minIdx], array[maxIdx]) = (array[maxIdx], array[minIdx]);
            return $"Новый массив: {string.Join(" ", array)}";
        }
    }
}