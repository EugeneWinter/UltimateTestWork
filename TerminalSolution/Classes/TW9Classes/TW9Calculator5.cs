using System;

namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator5
    {
        public double A { get; set; }
        public int N { get; set; }

        public TW9Calculator5(double ad, int n)
        {
            A = ad;
            N = n;
            if (N < 1)
            {
                throw new ArgumentException("N должно быть больше 0");
            }
        }

        public double CalculateA()
        {
            double q = 1;
            for (int i = 1; i < N; i++)
            {
                q += A * i;
            }
            return q;
        }

        public double CalculateB()
        {
            double q = 1;
            for (int i = 1; i < N; i++)
            {
                if (i % 2 == 0)
                {
                    q += A * i;
                }
                else
                {
                    q -= A * i;
                }
            }
            return q;
        }
    }
}