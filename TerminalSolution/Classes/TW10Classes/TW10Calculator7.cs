using System;

namespace TerminalSolution.Classes
{
    public class TW10Calculator7
    {
        public bool CalculateA(int n)
        {
            if (n <= 0) return false;
            return (n & (n - 1)) == 0;
        }
    }
}