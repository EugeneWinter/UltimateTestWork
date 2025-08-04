namespace TerminalSolution.Classes.TW4Classes
{
    public class TW4Calculator11
    {
        public double _x;
        public double _b;

        public TW4Calculator11(double x, double b)
            {
                _x = x;
                _b = b;
            }
            public double CalculateA()
            {

            return Math.Pow((_b + _x), 3);
            }
            public double CalculateC()
            {
            
            return Math.Log10(Math.Abs(_b));
            }
            public double CalculateY()
            {
            double a = CalculateA();
            double c = CalculateC();
                return Math.Pow(c, 2) + Math.Sqrt(Math.Abs(a));
            }
            public void DisplayResults11()
            {
                double a = CalculateA();
                double c = CalculateC();
                double y = CalculateY();

                Console.WriteLine($"a = {a}");
                Console.WriteLine($"c = {c}");
                Console.WriteLine($"y = {y}");
                Console.ReadLine();
            }
    }
}

