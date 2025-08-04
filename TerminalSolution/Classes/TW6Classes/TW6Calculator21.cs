namespace TerminalSolution.Classes.TW6Classes
{
    public class TW6Calculator21
    {
        public double A { get; set; }
        public double B { get; set; }


        public TW6Calculator21(double a)
        {
            A = a;
            if (A > 2 && A <= 5)
            {
                B = 12;
            }
            if (A > 5)
            {
                B = 13;
            }
            if (A < 2)
            {
                B = 11;
            }
        }
        public double CalculateA()
        {
            return B;
        }
    }
}
