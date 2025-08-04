using System;
using System.Collections.Generic;

namespace TerminalSolution.Classes
{
    public class TW10Calculator17
    {
        public bool IsEasy(int n)
        {
            for (int i = 2; i < n - 1; i++)
            {
                if (n % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        public List<int> Dividers(int n)
        {
            List<int> list = new List<int>();
            for (int i = 2; i < n; i++)
            {
                if (n % i == 0 && IsEasy(i))
                {
                    list.Add(i);
                }
            }
            return list;
        }
    }
}