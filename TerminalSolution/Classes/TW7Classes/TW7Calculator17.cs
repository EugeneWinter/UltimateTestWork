namespace TerminalSolution.Classes.TW7Classes
{
    public class TW7Calculator17
    {
        public double AX { get; set; }
        public double AY { get; set; }




        public TW7Calculator17(double ax, double ay)
        {
            AX = ax;
            AY = ay;
        }
        public bool CalculateA()
        {
            return AX > 0 && AY < 0;
        }
    }
}
