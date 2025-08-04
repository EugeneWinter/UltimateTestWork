namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator15
    {
        private double _y;
        private double _m;

        public TW3Calculator15(double y, double m)
        {
            _y = y;
            _m = m;

        }



        public double Calculate()
        {

            return (Math.Pow(_m, 2) + 2.8 * _m + 0.355) / (Math.Cos(2 * _y) + 3.6);

        }
    }
}
