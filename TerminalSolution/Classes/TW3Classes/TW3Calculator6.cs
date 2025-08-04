namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator6
    {
        private double _a;
        private double _b;
        private double _x;
        private double _y;

        public TW3Calculator6(double y, double x, double a, double b)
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