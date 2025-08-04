namespace TerminalSolution.Classes.TW7Classes
{
    public class TW7Calculator29
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C;

        public TW7Calculator29(double a, double b)
        {
            A = a;
            B = b;
            C = B * 3259 * 9461000000000;
        }
        public bool CalculateA()
        {
            return A > C;
        }
    }
}
