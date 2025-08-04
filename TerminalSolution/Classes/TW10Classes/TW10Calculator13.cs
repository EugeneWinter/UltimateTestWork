using System;

namespace TerminalSolution.Classes
{
    public class TW10Calculator13
    {
        public int CalculateA()
        {
            int q = 0;
            for (int i = -10; i < 10; i++)
            {
                if (i > 0 && i % 9 == 0)
                {
                    q += i;
                }
            }
            return q;
        }
    }
}