namespace TerminalSolution.Classes.TW7Classes
{
    public class TW7Calculator9
    {
        public double A { get; set; }
        public double R { get; set; }

        public TW7Calculator9(double a, double r)
        {
            A = a;
            R = r;
        }
        public bool CalculateA()
        {
            return Math.Pow(A, 2) > (Math.Pow(R, 2) * Math.PI);
        }
    }
}
