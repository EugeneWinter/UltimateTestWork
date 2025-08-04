namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator28
    {
        private double _z;
        private double _x;
        private double _c;
        private double _y;

        public TW3Calculator28(double z, double x, double c, double y)
        {
            _y = y;
            _z = z;
            _x = x;
            _c = c;
        }

        public double Calculate()
        {
            return (Math.Tan(Math.Pow(_x, 4) - 6) - Math.Pow(Math.Cos(_z + Math.Pow(_x, 3) * _y), 3 * _x)) / Math.Pow(Math.Cos(Math.Pow(_x, 3) * Math.Pow(_c, 2)), 2);
        }
    }
}
