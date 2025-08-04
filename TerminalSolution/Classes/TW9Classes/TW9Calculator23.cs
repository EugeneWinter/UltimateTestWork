namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator23
    {
        public int N { get; set; }

        public TW9Calculator23(int n)
        {
            N = n;
            if (N < 1)
            {
                throw new ArgumentException("N должно быть больше 0");
            }
        }

        public (int Factorial, double Result) Calculate()
        {
            int factorial = 1;
            double result = 0;
            for (int i = 1; i <= N; i++)
            {
                factorial *= i;
                result = Math.Pow(2, i) / i;
            }
            return (factorial, result);
        }
    }
}