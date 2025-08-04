namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator30
    {
        public int N { get; set; }

        public TW9Calculator30(int n)
        {
            N = n;
            if (N < 10)
            {
                throw new ArgumentException("N должно быть не меньше 10");
            }
        }

        public int Calculate()
        {
            int minDigit = 9;
            int number = N;
            while (number > 0)
            {
                int digit = number % 10;
                if (digit < minDigit)
                {
                    minDigit = digit;
                }
                number /= 10;
            }
            return minDigit;
        }
    }
}