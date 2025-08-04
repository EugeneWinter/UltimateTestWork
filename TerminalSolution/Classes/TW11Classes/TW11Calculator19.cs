namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator19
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
            int sum = 0;
            foreach (var num in array)
            {
                if (num < 0) break;
                sum += num;
            }
            return $"Сумма до первого отрицательного: {sum}";
        }
    }
}