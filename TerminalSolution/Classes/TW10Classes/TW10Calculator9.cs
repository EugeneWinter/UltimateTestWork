using System;
using System.Collections.Generic;
using System.Xml;

namespace TerminalSolution.Classes
{
    public class TW10Calculator9
{
    public List<int> CalculateA(int x)
    {
        List<int> result = new List<int>();
        for (int num = 2; num <= x; num++)
        {
            int sum = 0;
            for (int i = 1; i <= num / 2; i++)
            {
                if (num % i == 0) sum += i;
            }
            if (sum == num) result.Add(num);
        }
        return result;
    }
}
}