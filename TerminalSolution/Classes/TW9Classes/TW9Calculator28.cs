namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator28
    {
        public List<int> Calculate()
        {
            List<int> differences = new List<int>();
            for (int i = 22; i <= 88; i++)
            {
                differences.Add(i * i - (i - 1) * (i - 1));
            }
            return differences;
        }
    }
}