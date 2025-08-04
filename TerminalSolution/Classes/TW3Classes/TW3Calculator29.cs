namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator29
    {
        private double _y;
        private double _d;
        private double _x;

        public TW3Calculator29(double y, double d, double x)
        {
            _y = y;
            _d = d;
            _x = x;
        }

        public double Calculate()
        {
            return (Math.Pow(Math.Cos(_y), 2) + 2.4 * _d) / (Math.Exp(_y) + Math.Log(Math.Pow(Math.Sin(_x), 2) + 6));
        }
    }
}
