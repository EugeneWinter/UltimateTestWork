namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator27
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
            int max = array.Max();
            for (int i = 0; i < array.Length; i++)
                if (array[i] % 2 == 0) array[i] = max;
            return $"Новый массив: {string.Join(" ", array)}";
        }
    }
}