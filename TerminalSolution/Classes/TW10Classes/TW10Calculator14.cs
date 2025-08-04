using System;

namespace TerminalSolution.Classes
{
    public class TW10Calculator14
    {
        public List<int> CalculateA(int n)
        {
            if (n > 801 || n < 100)
            {
                throw new ArgumentException("n должно быть от 100 до 800");
            }
            List<int> result = new List<int>();
            for (int i = n; i < 800; i++)
            {
                result.Add(i);
            }
            return result;
        }
    }
}