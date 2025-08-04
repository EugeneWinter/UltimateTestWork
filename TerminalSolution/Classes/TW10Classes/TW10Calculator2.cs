using System;
using System.Collections.Generic;

namespace TerminalSolution.Classes
{
    public class TW10Calculator2()
    {

        public int CalculateA(int n)
        {
            if (n == 1) return 1;
            return n * CalculateA(n - 1);
        }
    }
}