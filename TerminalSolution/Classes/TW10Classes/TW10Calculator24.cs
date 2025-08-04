using System;

namespace TerminalSolution.Classes
{
    public class TW10Calculator24
    {
        public int CalculateA()
        {
            int q = 0;
            for (int i = 0; i < 100; i+=4)
            {
                
                 q += i;
                
            }
            return q;
        }
    }
}