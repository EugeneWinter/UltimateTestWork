namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator5
    {
        private double _x;
        private double _c;
        private double _y;
        private double _z;

        public TW3Calculator5(double x, double c, double y, double z)
        {
            _y = y;
            _z = z;
            _x = x;
            _c = c;
        }

        public double Calculate()
        {
            return (Math.Tan(Math.Pow(_x, 4) - 6) - Math.Pow(Math.Cos(_z + _x * _y), 3)) / Math.Pow(Math.Cos(Math.Pow(_x, 3) + Math.Pow(_c, 2)), 4);
        }
    }
}
