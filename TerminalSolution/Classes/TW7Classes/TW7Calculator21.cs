namespace TerminalSolution.Classes.TW7Classes
{
    public class TW7Calculator21
    {
        public double A { get; set; }
        public double R { get; set; }
        public double sSq;
        public double sCir;
        public TW7Calculator21(double a, double r)
        {
            A = a;
            R = r;
            sSq = Math.Pow(A, 2);
            sCir = Math.PI * Math.Pow(R, 2);
        }
        public bool CalculateA()
        {
            return sSq > sCir;
        }
    }
}
