namespace TerminalSolution.Classes.TW8Classes
{
    public class TW8Calculator21
    {
        public double A { get; set; }
        public double B { get; set; }

        public TW8Calculator21(double a, double b)
        {
            A = a;
            B = b;
        }

        public double[] CalculateA()
        {
            if (A * B < 0)
            {
                A = -A;
                B = -B;
            }
            else
            {
                A = 0;
                B = 0;
            }
            return new double[] { A, B };
        }
    }
}