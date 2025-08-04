namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator9
    {
        private double _y;
        private double _d;
        private double _x;

        public TW3Calculator9(double y, double d, double x)
        {
            _y = y;
            _d = d;
            _x = x;
        }

        public double Calculate()
        {
            return (Math.Pow(Math.Cos(_y), 3) + Math.Pow(2, _x) * _d) / (Math.Exp(_y) + Math.Log(Math.Pow(Math.Sin(_x), 2) + 7.4));
        }
    }
}