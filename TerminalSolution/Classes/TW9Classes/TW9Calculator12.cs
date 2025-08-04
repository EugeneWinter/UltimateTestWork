namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator12
    {
        public double X { get; set; }
        public int N { get; set; }

        public TW9Calculator12(double x, int n)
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
            int counter = 1;
            for (int i = 1; i < N; i += 2)
            {
                if (counter % 2 == 0)
                {
                    X += X * i / i;
                }
                else X -= X * i / i;
            }
            return X;
        }
    }
}