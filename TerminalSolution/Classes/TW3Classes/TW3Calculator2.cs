namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator2
    {
        private double _c;
        private double _x;
        private double _t;

        public TW3Calculator2(double c, double x, double t)
        {
            _c = c;
            _x = x;
            _t = t;
        }

        public double Calculate()
        {
            return Math.Pow(1 / Math.Tan(_c), 2) + (2 * Math.Pow(_x, 2) + 5) / Math.Sqrt(_c + _t);
        }
    }
}
