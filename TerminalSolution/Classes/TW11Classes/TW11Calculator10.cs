namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator10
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
            var negatives = array.Where(x => x < 0).Select(Math.Abs);
            double avg = negatives.Any() ? negatives.Average() : 0;
            int sum = array.Where(x => Math.Abs(x) > avg).Sum();
            return $"Сумма: {sum}";
        }
    }
}