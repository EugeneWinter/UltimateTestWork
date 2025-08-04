using System;

namespace TerminalSolution.Classes
{
    public class TW10Calculator5
    {
        public List<int> CalculateA()
        {
            List<int> result = new List<int>();
            for (int i = 1; i < 1000; i++)
            {
                if (i % 3 == 0 && i % 5 != 0 && SumDigits(i) % 3 == 0 && SumDigits(i) % 5 != 0)
                    result.Add(i);
            }
            return result;
        }

        private int SumDigits(int n)
        {
            return n.ToString().Sum(c => c - '0');
        }
    }
}