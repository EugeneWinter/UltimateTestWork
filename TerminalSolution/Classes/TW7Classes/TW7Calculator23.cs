namespace TerminalSolution.Classes.TW7Classes
{
    public class TW7Calculator23
    {
        public double A { get; set; }
        public double B { get; set; }

        public TW7Calculator23(double a, double b)
        {
            A = a;
            B = b;
        }
        public bool CalculateA()
        {
            return A > B * 3.6;
        }
    }
}
