using System;

namespace TerminalSolution.Classes
{
    public class TW10Calculator25
    {
        public int CalculateA(int n)
        {
            int q = n * n;
            for (int i = 1; i < n; i++)
            {
                if (i % 2 == 0)
                    q -= i * i;
            }
            return q;
        }
    }
}