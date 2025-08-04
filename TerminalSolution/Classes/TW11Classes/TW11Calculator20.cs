namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator20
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
            int count = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] % 3 == 0)
                {
                    array[i] = 0;
                    count++;
                }
            }
            return $"Количество замен: {count}\nНовый массив: {string.Join(" ", array)}";
        }
    }
}