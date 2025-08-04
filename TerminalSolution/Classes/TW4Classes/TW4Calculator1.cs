namespace TerminalSolution.Classes.TW4Classes
{
    public class TW4Calculator1
    {
        public double _x;
        public double _b;

        public TW4Calculator1(double x, double b) 
        {
            _x = x;
            _b = b;
        }
        public double CalculateA()
        { 
            return Math.Log10(_x); 
        }
        public double CalculateC() 
        {
            double a = CalculateA();
            return Math.Pow(a, 2) + Math.Sqrt(_b * _x);
        }
        public double CalculateY() 
        {
        double c = CalculateC();
            return Math.Exp(2 * _x) + 9.7 * c;
        }
        public void DisplayResults1() 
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
