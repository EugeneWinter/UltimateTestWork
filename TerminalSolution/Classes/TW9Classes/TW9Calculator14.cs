namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator14
    {
        public double X { get; set; }
        public int N { get; set; }

        public TW9Calculator14(double x, int n)
        {
            X = x;
            N = n;
            if (N < 1)
            {
                throw new ArgumentException("N должно быть больше 0");
            }
            else if (Math.Abs(X) > 1)
            {
                throw new ArgumentException("|X| должно быть меньше 1");
            }
        }

        public double CalculateA()
        {
            for (int i = 1; i < N; i++)
            {
                if (i % 2 == 0)
                {
                    X -= X * i / i;
                }
                else X += X * i / i;
            }
            return X;
        }
    }
}