namespace TerminalSolution.Classes.TW6Classes
{
    public class TW6Calculator15
    {
        public double A { get; set; }
        public double B { get; set; }

        public TW6Calculator15(double a, double b)
        {
            A = Convert.ToInt16(a);
            B = Convert.ToInt16(b);
        }
        public bool CalculateA()
        {
            return (A == 4 || A == 5) && (B == 4 || B == 5);
        }
    }
}
