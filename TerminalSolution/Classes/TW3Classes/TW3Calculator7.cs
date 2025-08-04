namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator7
    {
        private double _x;
        private double _y;
        private double _a;

        public TW3Calculator7(double x, double y, double a)
        {
            _x = x;
            _y = y;
            _a = a;
        }

        public double Calculate()
        {
            return (Math.Cos(Math.Pow(_x, 3) + 7) - Math.Sin(_y - _a)) / (Math.Log(Math.Pow(_x, 4)) + 2 * Math.Pow(Math.Sin(_x), 5));
        }
    }
}