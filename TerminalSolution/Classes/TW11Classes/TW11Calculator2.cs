namespace TerminalSolution.Classes.TW11Classes
{
    public class TW11Calculator2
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
            double avg = array.Average();
            array[4] = (int)Math.Round(avg);
            return $"Среднее: {avg:F2}\nНовый массив: {string.Join(" ", array)}";
        }
    }
}