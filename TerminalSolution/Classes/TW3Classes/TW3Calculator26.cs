namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator26
    {
        private double _x;
        private double _y;
        private double _k;

        public TW3Calculator26(double x, double y, double k)
        {
            _y = y;
            _x = x;
            _k = k;
        }

        public double Calculate()
        {
            return (Math.Log(Math.Pow(_x, 3) + _y) - Math.Pow(_y, 4)) / (Math.Exp(_y) + 5.4 * Math.Pow(_k, 3));
        }
    }
}
