using System;
using System.Collections.Generic;

namespace TerminalSolution.Classes
{
    public class TW10Calculator21
    {
        public double Calculator()
        {
            double result = Math.Pow(201, 3);
            for (int i = 199; i > 0; i -= 2)
            {
                result /= 2;
            }
            return result;
        }
    }
}