namespace TerminalSolution.Classes.TW7Classes
{
    public class TW7Calculator7
    {
        public double AX { get; set; }
        public double AY { get; set; }
        public double R { get; set; }


        public TW7Calculator7(double ax, double ay, double r)
        {
            AX = ax;
            AY = ay;
            R = r;
        }
        public bool CalculateA()
        {
            return AX < R && AX > -R && AY < R && AY > -R;
        }
    }
}
