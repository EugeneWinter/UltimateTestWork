namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator11
    {
        string[] BinaryNumbers;

        public TW13Calculator11(string[] binaryNumbers)
        {
            BinaryNumbers = binaryNumbers;
        }

        public string CalculatorA()
        {
            var result = BinaryNumbers.GroupBy(x => x)
                                      .Where(g => g.Count() <= 2)
                                      .SelectMany(g => g)
                                      .ToArray();

            string output = "Исходный массив:\n" + string.Join(", ", BinaryNumbers) + "\n\n" +
                           "Массив после удаления элементов, встречающихся более двух раз:\n" + string.Join(", ", result);

            return output;
        }
    }
}