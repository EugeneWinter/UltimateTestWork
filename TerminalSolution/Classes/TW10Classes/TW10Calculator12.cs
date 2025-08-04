using System;

namespace TerminalSolution.Classes
{
    public class TW10Calculator12
    {
        public int CalculateA()
        {
            int product = 1;
            for (int i = -79; i <= 79; i += 2)
            {
                if (i % 7 == 0 && i != 0) product *= i;
            }
            return product;
        }
    }
}