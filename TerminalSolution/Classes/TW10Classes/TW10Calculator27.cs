using System;

namespace TerminalSolution.Classes
{
    public class TW10Calculator27
    {
        public int CalculateA(int n, int m)
        {
            int q = 0;
            for (int i = m; i < n; i++)
            {
               
                    q *= i * i * i;
            }
            return q;
        }
    }
}