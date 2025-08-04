namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator13
    {
        private double _b;
        private double _a;
        private double _x;

        public TW3Calculator13(double a, double b, double x)
        {
            _a = a;
            _b = b;
            _x = x;
        }



        public double Calculate()
        {
            return _a / (_x - _a) + (Math.Pow(_b, _x) + Math.Pow(Math.Cos(_x), 3)) / (Math.Pow(Math.Log2(_a), 3) + 4.5);
        }
    }
}
