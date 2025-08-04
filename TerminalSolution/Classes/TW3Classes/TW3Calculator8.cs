namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator8
    {
        private double _a;
        private double _y;
        private double _c;
        private double _x;

        public TW3Calculator8(double y, double c, double a, double x)
        {
            _y = y;
            _c = c;
            _x = x;
            _a = a;
        }

        public double Calculate()
        {
            return (Math.Pow(_a, 5) + Math.Pow(Math.Sin(_y - _c), 4)) / (Math.Pow(Math.Sin(_x + _y), 3) + Math.Abs(_x - _y));
        }
    }
}
