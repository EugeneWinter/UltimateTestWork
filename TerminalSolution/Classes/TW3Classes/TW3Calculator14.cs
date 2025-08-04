namespace TerminalSolution.Classes.TW3Classes
{
    public class TW3Calculator14
    {
        private double _x;

        public TW3Calculator14(double x)
        {
            _x = x;
        }



        public double Calculate()
        {

            return Math.Sin(Math.Pow(Math.Pow(_x, 2) + 4, 3) + 4.3) / Math.Pow(Math.Sin(Math.Pow(_x, 4)), 3);

        }
    }
}
