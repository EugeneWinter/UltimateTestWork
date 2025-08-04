namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator30
    {
        private double _x;

        public TW3Calculator30(double x)
        {
            _x = x;
        }

        public double Calculate()
        {
            return Math.Sqrt(Math.Pow(3 + _x, 6) - Math.Log(_x)) / (Math.Exp(0) + Math.Asin(6 * Math.Pow(_x, 2)));
        }
    }
}