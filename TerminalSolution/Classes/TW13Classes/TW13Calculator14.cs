namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator14
    {
        public (string Original, string Modified) Calculate(string[] binaryNumbers)
        {
            int[] decimalNumbers = binaryNumbers.Select(b => Convert.ToInt32(b, 2)).ToArray();

            Array.Sort(decimalNumbers);
            Array.Reverse(decimalNumbers);

            int sum = decimalNumbers.Sum();

            string original = "Исходный массив (двоичный):\n" + string.Join(", ", binaryNumbers);
            string modified = "Упорядоченный массив (десятичный):\n" + string.Join(", ", decimalNumbers) +
                             "\nСумма чисел: " + sum;

            return (original, modified);
        }
    }
}