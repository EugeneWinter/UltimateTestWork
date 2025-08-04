namespace TerminalSolution.Classes.TW9Classes
{
    public class Calculator3
    {
        public double A { get; set; }
        public int N { get; set; }

        public Calculator3(double ad, int n)
        {
            A = ad;
            N = n;
            if (N < 1)
            {
                throw new ArgumentException("N должно быть больше 0");
            }
        }

        public double CalculateA()
        {
            return Math.Pow(A, N);
        }
    }
}