namespace TerminalSolution.Classes.TW13Classes
{
    public class TW13Calculator15(int size)
    {
        string[] Num = { "101", "111", "10", "1100", "1001" };
        public string CalculatorA()
        {
            int[] Num2 = Num.Select(b => Convert.ToInt32(b, 2)).ToArray();

            Array.Sort(Num2);

            double average = Num2.Average();

            return $"Упорядоченный массив по возрастанию:" + string.Join(" ", average);

        }
    }
}