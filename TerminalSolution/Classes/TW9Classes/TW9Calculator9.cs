namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator9
    {
        public double N { get; set; }

        public TW9Calculator9(int n)
        {
            N = n;
            if (N < 1)
            {
                throw new ArgumentException("N должно быть больше 0");
            }
        }

        public double CalculateA()
        {
            for (double i = N; i > 0; i--)
            {
                N *= i;
            }
            return N;
        }
    }
}