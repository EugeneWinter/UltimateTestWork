namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator14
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
            int sum = array.Where((x, i) => i % 2 != 0).Sum();
            for (int i = 0; i < array.Length; i++)
                if (array[i] % 3 == 0) array[i] = sum;
            return $"Новый массив: {string.Join(" ", array)}";
        }
    }
}