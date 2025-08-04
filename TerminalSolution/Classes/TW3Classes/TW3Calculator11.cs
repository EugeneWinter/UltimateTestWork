namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator11
    {
        private double _y;
        private double _x;

        public TW3Calculator11(double y, double x)
        {
            _y = y;
            _x = x;
        }



        public double Calculate()
        {

            return 2.33 * Math.Log(Math.Sqrt(1 + Math.Pow(Math.Cos(_y), 2))) / (Math.Exp(_y) + Math.Pow(Math.Sin(_x), 2));

        }
    }
}
