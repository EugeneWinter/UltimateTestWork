using System;

namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator7
    {
        public int N { get; set; }
        public double K { get; set; }

        public TW9Calculator7(int n, int k)
        {
            N = n;
            K = k;
            if (N < 1)
            {
                throw new ArgumentException("N должно быть больше 0");
            }
            else if (N < 3 * K)
            {
                throw new ArgumentException("N должно быть больше 3K");
            }
        }
        public double CalculateA()
        {
            int q = 0;
            for (int i = 0; i < N; i++)
            {
                if (i > 3 * K)
                    q = i;
            }
            return q;
        }
        public double CalculateB()
        {
            return K * 3;
        }
    }
}