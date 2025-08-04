namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator29
    {
        public double DA { get; set; }
        public int N { get; set; }

        public TW9Calculator29(double da, int n)
        {
            DA = da;
            N = n;
            if (N < 1)
            {
                throw new ArgumentException("N должно быть больше 0");
            }
        }

        public List<double> Calculate()
        {
            List<double> differences = new List<double>();
            for (int i = 1; i <= N; i++)
            {
                differences.Add(DA * DA - i * i);
            }
            return differences;
        }
    }
}