namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator25
    {
        private double _a;
        private double _y;
        private double _x;

        public TW3Calculator25(double a, double y, double x)
        {
            _a = a;
            _y = y;
            _x = x;
        }

        public double Calculate()
        {
            return (Math.Pow(1 / Math.Tan(Math.Pow(_a, 3)), 3) + Math.Pow(Math.Atan(_a), 2)) / Math.Sqrt(Math.Pow(_y, Math.Tan(_x)));
        }
    }
}
