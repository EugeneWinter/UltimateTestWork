namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator25
    {
        public int N { get; set; }

        public TW9Calculator25(int n)
        {
            N = n;
            if (N < 10)
            {
                throw new ArgumentException("N должно быть не меньше 10");
            }
        }

        public (int FirstDigit, int SumDigits) Calculate()
        {
            int firstDigit = N;
            while (firstDigit >= 10)
            {
                firstDigit /= 10;
            }

            int sumDigits = 0;
            int number = N;
            while (number > 0)
            {
                sumDigits += number % 10;
                number /= 10;
            }

            return (firstDigit, sumDigits);
        }
    }
}