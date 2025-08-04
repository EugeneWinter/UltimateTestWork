namespace TerminalSolution.Classes.TW4Classes
{
    public class TW4Calculator27
    {
        public double _t;
        public double _a;

        public TW4Calculator27(double t, double a)
            {
                _t = t;
                _a = a;
            }
            public double CalculateC()
            {
                return Math.Pow(_t, 2) + Math.Sqrt(_a);
            }
            public double CalculateX()
            {
                double c = CalculateC();
                return Math.Log10(Math.Abs(c * _t)) + Math.Pow(_a, 2);
            }
            public double CalculateY()
            {
                double x = CalculateX();
                return Math.Tan(4 * x) + Math.Sin(Math.Pow(x, 2));
            }
            public void DisplayResults27()
            {
                double y = CalculateY();
                double x = CalculateX();
                double c = CalculateC();

                Console.WriteLine($"y = {y}");
                Console.WriteLine($"x = {x}");
                Console.WriteLine($"c = {c}");
                Console.ReadLine();
            }
    }
}

