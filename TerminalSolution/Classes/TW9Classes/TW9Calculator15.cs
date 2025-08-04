namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator15
    {
        public double X { get; set; }
        public int N { get; set; }

        public TW9Calculator15(double x, int n)
        {
            X = x;
            N = n;
            if (Math.Abs(X) >= 1)
            {
                throw new ArgumentException("|X| должно быть меньше 1");
            }
            if (N <= 0)
            {
                throw new ArgumentException("N должно быть больше 0");
            }
        }

        public double CalculateA()
        {
            double result = 0;
            for (int i = 0; i <= N; i++)
            {
                double term = Math.Pow(-1, i) * Math.Pow(X, 2 * i + 1) / (2 * i + 1);
                result += term;
            }
            return result;
        }
    }
}