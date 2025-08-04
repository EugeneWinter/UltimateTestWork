using System;

namespace TerminalSolution.Classes
{
    public class TW10Calculator18
    {
        TW10Calculator17 calculator17 = new TW10Calculator17();
        public List<int> Calculator()
        {
            int a = 0;
            int counter = 0;
            List<int> result = new List<int>();
            while (counter < 100)
            {
                a++;
                if (calculator17.IsEasy(a))
                {
                    counter++;
                    result.Add(a);
                }
            }
            return result;
        }

    }
}