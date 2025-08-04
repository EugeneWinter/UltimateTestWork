namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator24
    {
        public int N { get; set; }

        public TW9Calculator24(int n)
        {
            N = n;
            if (N < 10)
            {
                throw new ArgumentException("N должно быть не меньше 10");
            }
        }

        public int Calculate()
        {
            int maxDigit = 0;
            int number = N;
            while (number > 0)
            {
                int digit = number % 10;
                if (digit > maxDigit)
                {
                    maxDigit = digit;
                }
                number /= 10;
            }
            return maxDigit;
        }
    }
}