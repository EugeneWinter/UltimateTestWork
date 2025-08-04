namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator24
    {
        private double _a;
        private double _b;
        private double _x;
        private double _z;

        public TW3Calculator24(double a, double b, double x, double z)
        {
            _a = a;
            _b = b;
            _x = x;
            _z = z;
        }

        public double Calculate()
        {
            return (Math.Pow(Math.Cos(_b * Math.Pow(_x, 5)), 7) - (Math.Sin(Math.Pow(_a, 2)) + Math.Cos(Math.Pow(_x, 3) + Math.Pow(_z, 5) - Math.Pow(_a, 2)))) / (Math.Asin(Math.Pow(_a, 2)) + Math.Acos(Math.Pow(_x, 7) - Math.Pow(_a, 2)));
        }
    }
}
