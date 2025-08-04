namespace TerminalSolution.Classes.TW6Classes
{
    public class TW6Calculator11
    {
        public double A { get; set; }
        public double B { get; set; }


        public TW6Calculator11(double a)
        {
            A = a;
            if (A >= 4000 && A < 6000)
                B = 0.95;
            else if (A >= 6000 && A <= 10000)
                B = 0.9;
            else B = 1;
        }
        public double CalculateA()
        {
            return A * B;
        }
    }
}
