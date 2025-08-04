namespace TerminalSolution.Classes.TW6Classes
{
    public class TW6Calculator19
    {
        public double A { get; set; }
        public double B { get; set; }


        public TW6Calculator19(double a)
        {
            A = a;
            if (A >= 5 && A < 10)
                B = 0.98;
            else if (A >= 10 && A <= 20)
                B = 0.9;
            else B = 1;
        }
        public double CalculateA()
        {
            return B;
        }
    }
}