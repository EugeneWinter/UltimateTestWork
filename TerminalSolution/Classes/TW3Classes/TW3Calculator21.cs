namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator21
    {
        private double _z;
        private double _x;
        private double _a;


        public TW3Calculator21(double z, double a, double x)
        {
            _z = z;
            _x = x;
            _a = a;
        }

        public double Calculate()
        {
            return Math.Pow(_z + Math.Sqrt(_z * _x), 1.5) / (Math.Exp(_x) + Math.Pow(_a, 5) * Math.Atan(_x));
        }
    }
}
