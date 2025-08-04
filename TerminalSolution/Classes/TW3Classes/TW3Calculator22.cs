namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator22
    {
        private double _y;
        private double _x;

        public TW3Calculator22(double y, double x)
        {
            _y = y;
            _x = x;
        }

        public double Calculate()
        {
            return Math.Cos(Math.Pow(_x, 2) + 2) + (3.5 * Math.Pow(_x, 2) + 1) / Math.Pow(Math.Cos(_y), 2);
        }
    }
}
