using System;
using System.Collections.Generic;

namespace TerminalSolution.Classes
{
    public class TW10Calculator10
    {
        public int CalculateA(int n, int m)
        {
            int q = 0;
            for (int i = m; i < n; i++)
            {
                q += i * i;
            }
            return q;
        }
    }
}