namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator20
    {
        public int N { get; set; }

        public TW9Calculator20(int n)
        {
            N = n;
        }

        public List<int> Calculate()
        {
            List<int> numbers = new List<int>();
            for (int i = 1; i <= N; i++)
            {
                if (i % 5 == 0 && i % 2 != 0)
                {
                    numbers.Add(i);
                }
            }
            return numbers;
        }
    }
}