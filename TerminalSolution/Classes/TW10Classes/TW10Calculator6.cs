using System;

namespace TerminalSolution.Classes
{
    public class TW10Calculator6
    {
        public List<int> CalculateA(int n)
        {
            List<int> result = new List<int>();
            for (int i = 0; i < n; i++)
            {
                if (i % 5 == 0)
                {
                    result.Add(i);
                }
            }
            return result;
        }
    }
}