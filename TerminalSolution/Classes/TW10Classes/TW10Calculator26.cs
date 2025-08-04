using System;

namespace TerminalSolution.Classes
{
    public class TW10Calculator26
    {
        public List<int> CalculateA()
        {
            List<int> result = new List<int>();
            
            for (int i = 101; i <= 200; i+=2)
            {
                result.Add(i);
            }
            return result;
        }
    }
}