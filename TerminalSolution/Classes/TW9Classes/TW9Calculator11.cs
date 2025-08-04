namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator11
    {
        public double X { get; set; }
        public int N { get; set; }

        public TW9Calculator11(double x, int n)
        {
            X = x;
            N = n;
            if (N < 1)
            {
                throw new ArgumentException("N должно быть больше 0");
            }
        }

        public double CalculateA()
        {
            double q = 1;
            for (int i = 0; i < N; i++)
            {
                q += X * i / i;
            }
            return q;
        }
    }
}