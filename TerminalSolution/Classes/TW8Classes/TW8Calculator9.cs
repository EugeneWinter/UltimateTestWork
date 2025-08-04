namespace TerminalSolution.Classes.TW8Classes
{
    public class TW8Calculator9
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }
        public double D { get; set; }

        public TW8Calculator9(double a, double b, double c, double d)
        {
            A = a;
            B = b;
            C = c;
            D = d;
        }
        public double CalculateA()
        {
            return A * C + A * B * D;
        }
    }
}
