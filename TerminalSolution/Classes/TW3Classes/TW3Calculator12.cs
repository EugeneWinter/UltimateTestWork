namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator12
    {
        private double _x;
        private double _y;
        private double _a;

        public TW3Calculator12(double x, double y, double a)
        {
            _x = x;
            _y = y;
            _a = a;
        }



        public double Calculate()
        {

            return (Math.Pow(Math.Cos(Math.Abs(_y + _x)), 3) - (_x + _y)) / Math.Pow(Math.Atan(_x + _a), 4) * Math.Pow(_x, 5);

        }
    }
}
