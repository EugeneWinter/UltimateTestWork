using System;

namespace TerminalSolution.Classes
{
    public class TW10Calculator3
    {
        public List<double> CalculateA(int n)
        {
            List<double> result = new List<double>();
            for (int i = 0; i < n; i++)
            {
                result.Add(i * i);
            }
            return result;
        }
    }
}