namespace TerminalSolution.Classes.TW5Classes
{
    public class TW5Calculator15
    {
        public double A { get; set; }

        public TW5Calculator15(double a15)
        {
            A = a15;
        }
        public bool CalculateA()
        {
            return (A > -137 && A < -51) || (A > 55 && A < 123);
        }
        public void DisplayResults15()
        {
            bool ResultA = CalculateA();

            Console.WriteLine($"A = {ResultA}");
            Console.ReadLine();
        }
    }
}
