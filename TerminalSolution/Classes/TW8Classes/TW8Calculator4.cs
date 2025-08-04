namespace TerminalSolution.Classes.TW8Classes
{
    public class TW8Calculator4
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }

        public TW8Calculator4(double a, double b, double c)
        {
            A = a;
            B = b;
            C = c;
        }

        public bool CalculateA()
        {
            double[] sides = { A, B, C };
            Array.Sort(sides);
            return Math.Abs(sides[2] * sides[2] - (sides[0] * sides[0] + sides[1] * sides[1])) < 0.0001;
        }
    }
}