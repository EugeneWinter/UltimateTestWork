using System;

namespace TerminalSolution.Classes
{
    public class TW10Calculator19
    {
        public int CalculateA(int n, int m)
        {
            int q = 1;
            for (int i = m; i < n; i++)
            {
                if (i % 2 != 0)
                    q += i * i;
            }
            return q;
        }
    }
}