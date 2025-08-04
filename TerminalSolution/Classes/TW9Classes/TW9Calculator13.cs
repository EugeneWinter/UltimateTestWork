namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator13
    {
        public double X { get; set; }
        public int N { get; set; }

        public TW9Calculator13(double x, int n)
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
            for (int i = 0; i < N; i += 2)
            {
                if (i % 4 == 0)
                {
                    q += X * i / i;
                }
                else X -= X * i / i;
            }
            return q;
        }
    }
}