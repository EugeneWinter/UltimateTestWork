namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator18
    {
        public double D { get; set; }

        public TW9Calculator18(double d)
        {
            D = d;
            if (D <= 0)
            {
                throw new ArgumentException("D должно быть больше 0");
            }
        }

        public (int K, double AKMinus1, double AK) Calculate()
        {
            double A1 = 2;
            double A2 = 2 + 1 / A1;
            int K = 2;
            while (Math.Abs(A2 - A1) >= D)
            {
                A1 = A2;
                A2 = 2 + 1 / A1;
                K++;
            }
            return (K, A1, A2);
        }
    }
}