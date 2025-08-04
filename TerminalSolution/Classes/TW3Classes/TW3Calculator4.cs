namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator4
    {
        private double _x;
        private double _y;

        public TW3Calculator4(double x, double y)
        {
            _x = x;
            _y = y;
        }

        public double Calculate()
        {
            return Math.Sqrt(Math.Pow(2 + _y, 2) + Math.Pow(Math.Sin(_y + 5), 1 / 7)) / (Math.Log(_x + 1) - Math.Pow(_y, 3));
        }
    }
}