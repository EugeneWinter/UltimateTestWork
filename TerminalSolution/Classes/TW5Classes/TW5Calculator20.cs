namespace TerminalSolution.Classes.TW5Classes
{
    public class TW5Calculator20
    {
        public double X;

        public TW5Calculator20(double x20)
        {
            X = x20;
        }
        public double CalculateA()
        {
            return 1 - Math.Cos(3 * X);
        }
        public double CalculateB()
        {
            return X / Math.Pow(X - 3, 2);
        }
        public void DisplayResults20()
        {
            Console.WriteLine($"Область определения = {CalculateA()} : {CalculateB()}");
            Console.ReadLine();
        }
    }
}