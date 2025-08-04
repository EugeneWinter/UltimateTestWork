namespace TerminalSolution.Classes.TW5Classes
{
    public class TW5Calculator5
    {
        public double A { get; set; }
        public double B { get; set; }


        public TW5Calculator5(double a5, double b5)
        {
            A = a5;
            B = b5;
        }
        public bool CalculateA()
        {
            return A % 2 == 0 && B % 2 == 0;
        }
        public void DisplayResults5()
        {
            bool ResultA = CalculateA();

            Console.WriteLine($"A = {ResultA}");
            Console.ReadLine();
        }
    }
}
