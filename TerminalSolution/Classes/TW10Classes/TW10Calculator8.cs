namespace TerminalSolution.Classes
{
    public class TW10Calculator8
    {
        public List<int> CalculateA(int n)
        {
            List<int> result = new List<int>();
            while (n % 2 == 0)
            {
                result.Add(2);
                n /= 2;
            }
            for (int i = 3; i < n; i += 2)
            {
                while (n % i == 0)
                {
                    result.Add(i);
                    n /= i;
                }
            }
            if (n > 2)
            {
                result.Add(n);
            }
            return result;
        }
    }
}