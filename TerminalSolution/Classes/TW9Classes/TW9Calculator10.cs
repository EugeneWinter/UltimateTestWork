namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator10
    {
        public double N { get; set; }

        public TW9Calculator10(int n)
        {
            N = n;
            if (N < 1)
            {
                throw new ArgumentException("N должно быть больше 0");
            }
        }

        public double CalculateA()
        {
            double q = 2;
            for (double i = N; i > 0; i--)
            {
                q *= 1 / i;
            }
            return q;
        }
    }
}