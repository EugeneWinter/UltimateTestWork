namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator10
    {
        private double _x;
        private double _y;

        public TW3Calculator10(double x, double y)
        {
            _y = y;
            _x = x;
        }

        public double Calculate()
        {
            return (Math.Exp(Math.Pow(_x, 3)) + Math.Pow(Math.Cos(_x - 4), 2)) / (Math.Atan(_x) + 5.2 * _y);
        }
    }
}
