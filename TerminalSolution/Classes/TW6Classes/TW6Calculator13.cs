namespace TerminalSolution.Classes.TW6Classes
{
    public class TW6Calculator13
    {
        public double T { get; set; }
        public double DT { get; set; }
        public double S { get; set; }
        public double DW { get; set; }

        public TW6Calculator13(double t, double dt, double s, int dw)
        {
            T = t;
            DT = dt;
            S = s;
            DW = dw;
        }

        public double CalculateA()
        {
            if (S >= 1 || S < 8)
            {
                S *= 0.8;
            }
            if (DW == 6 || DW == 7)
            {
                S *= 0.9;
            }
            return S * DT;
        }
    }
}
