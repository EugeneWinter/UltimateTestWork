using System;
using System.Collections.Generic;

namespace TerminalSolution.Classes
{
    public class TW10Calculator28
    {
        public List<int> Calculate(int n, int m)
        {
            List<int> result = new List<int>();
            {
                for (int i = m; i < n; i+=2)
                {
                    result.Add(i);
                }
                return result;
            }
        }
    }
}