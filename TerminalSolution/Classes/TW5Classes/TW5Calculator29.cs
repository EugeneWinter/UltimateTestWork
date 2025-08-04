namespace TerminalSolution.Classes.TW5Classes
{
    public class TW5Calculator29
    {
        public double X;

        public TW5Calculator29(double x29)
        {
            X = x29;
        }
        public bool CalculateA()
        {
            return 2 * X / Math.PI != 0;
        }
        public void DisplayResults29()
        {
            Console.WriteLine($"A = {CalculateA()}");
            Console.ReadLine();
        }
    }
}