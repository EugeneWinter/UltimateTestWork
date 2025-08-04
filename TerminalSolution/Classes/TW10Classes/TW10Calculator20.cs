using System;
using System.Collections.Generic;

namespace TerminalSolution.Classes
{
    public class TW10Calculator20
    {
        private int N;

        public TW10Calculator20(int n)
        {
            N = n;
        }

        public int CalculatorA()
        {
            int preResult = 1;
            int result = 0;
            for (int i = 1; i < N; i++)
            {
                for (int j = i; j < 2 * i; j++)
                {
                    preResult *= j;
                }
                result += preResult;
                preResult = 0;
            }
            return result;
        }
    }
}