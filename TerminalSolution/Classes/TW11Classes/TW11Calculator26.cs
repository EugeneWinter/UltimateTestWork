namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator26
    {
        public double[] InputArray(string input, int size)
        {
            var values = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                             .Select(double.Parse)
                             .ToArray();
            if (values.Length != size) throw new Exception($"Требуется {size} чисел");
            return values;
        }
        public string Calculate(double[] array)
        {
            double prodPos = array.Where(x => x > 0).Aggregate(1.0, (a, b) => a * b);
            double prodNeg = array.Where(x => x < 0).Select(Math.Abs).Aggregate(1.0, (a, b) => a * b);
            return $"Разность произведений: {prodPos - prodNeg}";
        }
    }
}