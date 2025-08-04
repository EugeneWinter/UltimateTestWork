namespace TerminalSolution.Classes.TW8Classes
{
    public class TW8Calculator8
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }

        public TW8Calculator8(double a, double b, double c)
        {
            A = a;
            B = b;
            C = c;
        }

        public bool CalculateA()
        {
            return A == B || B == C || A == C;
        }
    }
}