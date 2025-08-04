namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator23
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
            int sumEvenIdx = array.Where((x, i) => i % 2 == 0).Sum();
            int prodOddVal = array.Where(x => x % 2 != 0).Aggregate(1, (a, b) => a * b);
            return $"Сумма четных индексов: {sumEvenIdx}\nПроизведение нечетных значений: {prodOddVal}";
        }
    }
}