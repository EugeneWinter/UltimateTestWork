using System;
using System.Collections.Generic;

namespace TerminalSolution.Classes
{
    public class TW10Calculator16
    {
        public List<int> CalculatorA(int P, int Q)
        {
            List<int> result = new List<int>();
            List<int> dividers1 = new List<int>();
            List<int> dividers2 = new List<int>();
            List<int> dividers3 = new List<int>();

            for (int i = 2; i < Q; i++)
            {
                if (Q % i == 0)
                    dividers1.Add(i);
            }

            for (int i = 2; i < P; i++)
            {
                if (P % i == 0)
                    dividers2.Add(i);
            }

            foreach (int i in dividers1)
            {
                for (int j = 2; j < i; j++)
                {
                    if (i % j == 0)
                        dividers3.Add(j);

                }
                if (dividers3.Intersect(dividers2).Any())
                    result.Add(i);
            }
            return result;
        }
    }
}