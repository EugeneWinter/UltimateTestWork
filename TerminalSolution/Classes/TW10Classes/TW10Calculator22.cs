using System;
using System.Collections.Generic;

namespace TerminalSolution.Classes
{
    public class TW10Calculator22
    {
        public int CalculateA(int n, int m)
        {
            int q = n;
            for (int i = m; i < n; i++)
            {
                q -= i ;
            }
            return q * q;
        }
    }
}