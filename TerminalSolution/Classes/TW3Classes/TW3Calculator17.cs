namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator17
    {
        private double _y;
        private double _x;
        private double _a;
        private double _b;

        public TW3Calculator17(double y, double x, double a, double b)
        {
            _y = y;
            _x = x;
            _a = a;
            _b = b;
        }

        public double Calculate()
        {
            return (Math.Sqrt(_x + _b - _a) + Math.Log(_y)) / Math.Atan(_b + _a);
        }
    }
}
