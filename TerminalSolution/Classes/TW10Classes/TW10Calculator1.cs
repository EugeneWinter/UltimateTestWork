using System;
using System.Collections.Generic;

namespace TerminalSolution.Classes
{
    public class TW10Calculator1
    {

        public List<double> CalculateA(List<int> Values, double n)
        {
            List<double> numbers = new List<double>();
            foreach (double i in Values)
            {
                numbers.Add(Math.Pow(i, n));
            }
            return numbers;
        }
    }
}