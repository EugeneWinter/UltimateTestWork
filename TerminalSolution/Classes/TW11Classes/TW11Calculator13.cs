namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator13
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
            int min = array.Min();
            return $"Сумма: {max + min}\nРазность: {max - min}";
        }
    }
}