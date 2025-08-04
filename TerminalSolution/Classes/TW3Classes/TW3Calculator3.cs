namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator3
    {
        private double _h;
        private double _y;

        public TW3Calculator3(double h, double y)
        {
            _h = h;
            _y = y;
        }

        public double Calculate()
        {
            return (Math.Tan(Math.Pow(_y, 3) - Math.Pow(_h, 4)) + Math.Pow(_h, 2)) / (Math.Pow(Math.Sin(_h), 3) + _y);
        }
    }
}
