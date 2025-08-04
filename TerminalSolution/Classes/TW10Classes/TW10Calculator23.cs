using System;

namespace TerminalSolution.Classes
{
    public class TW10Calculator23
    {
        public int CalculateA()
        {
            int q = 0;
            for (int i = -20; i < 20; i++)
            {
                if (i < 0 && i % 5 == 0)
                {
                    q += i;
                }
            }
            return q;
        }
    }
}