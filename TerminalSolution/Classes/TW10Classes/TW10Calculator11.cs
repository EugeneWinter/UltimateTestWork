using System;
using System.Collections.Generic;

namespace TerminalSolution.Classes
{
    public class TW10Calculator11
    {
        public int CalculateA(int n, int m)
        {
            int q = 0;
            for (int i = m; i < n; i++)
            {
                if (i % 2 != 0)
                    q += i * i;
            }
            return q;
        }
    }
}