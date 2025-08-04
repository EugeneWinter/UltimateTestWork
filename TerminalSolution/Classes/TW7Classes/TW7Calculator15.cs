namespace TerminalSolution.Classes.TW7Classes
{
    public class TW7Calculator15
    {
        public double AX { get; set; }
        public double AY { get; set; }
        public double BX { get; set; }
        public double BY { get; set; }



        public TW7Calculator15(double ax, double ay, double bx, double by)
        {
            AX = ax;
            AY = ay;
            BX = bx;
            BY = by;
        }
        public bool CalculateA()
        {
            return AX + AY < BX + BY;
        }
    }
}
