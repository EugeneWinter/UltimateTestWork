namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator16
    {
        private double _y;
        private double _t;
        private double _x;

        public TW3Calculator16(double y, double t, double x)
        {
            _y = y;
            _t = t;
            _x = x;
        }

        public double Calculate()
        {
            return (Math.Pow(Math.Sin(_x), 3) + Math.Log(2 * _y + 3 * _x)) / (Math.Pow(_t, Math.E) + Math.Sqrt(_x));
        }
    }
}
