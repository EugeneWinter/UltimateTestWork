using System;

namespace TerminalSolution.Classes
{
    public class TW10Calculator15
    {
        public List<int> CalculateA(int n)
        {
            List<int> result = [];
            List<int> dividers = [];
            List<int> dividers2 = [];
            for (int i = 2; i < n; i++)
            {
                if (n % i == 0)
                {
                    dividers.Add(i);
                }
            }
            for (int i = 2; i < n - 1; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    if (i % j == 0)
                    {
                        dividers2.Add(j);
                    }
                }
                if (!dividers.Intersect(dividers2).Any())
                {
                    result.Add(i);
                }
                dividers2.Clear();
            }
            return result;
        }
    }
}