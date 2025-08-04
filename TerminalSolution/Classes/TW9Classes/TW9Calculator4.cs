using System;
using System.Collections.Generic;

namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator4
    {
        public double A { get; set; }
        public int N { get; set; }

        public TW9Calculator4(double ad, int n)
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
            return Math.Pow(A, N);
        }
        public List<int> CalculateB()
        {
            List<int> doubles = new List<int>();
            for (int i = 1; i < N; i++)
            {
                if(Math.Pow(A, i) % 1 == 0)
                    doubles.Add(Convert.ToInt32(Math.Pow(A, i)));
            }
            return doubles;
        }
    }
}