namespace TerminalSolution.Classes.TW6Classes
{
    public class TW6Calculator3
    {
        public double K { get; set; }
        public double L { get; set; }
        public double M { get; set; }
        public double N { get; set; }



        public TW6Calculator3(double k, double l, double m, double n)
        {
            K = k;
            L = l;
            M = m;
            N = n;
        }
        public bool CalculateA()
        {
            return (N + M) > K && N > K == M < L;
        }
    }
}
