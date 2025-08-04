namespace TerminalSolution.Classes.TW6Classes
{
    public class TW6Calculator12
    {
        public double K { get; set; }
        public double L { get; set; }
        public double M { get; set; }
        public double N { get; set; }



        public TW6Calculator12(double k, double l, double m, double n)
        {
            K = k;
            L = l;
            M = m;
            N = n;
        }
        public bool CalculateA()
        {
            return (K + L + M + N) > 0 && (K > 0 == (2 * M > L)) && (K < 0 == N > 3 * L);
        }
    }
}
