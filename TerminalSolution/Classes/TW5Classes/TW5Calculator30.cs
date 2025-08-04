namespace TerminalSolution.Classes.TW5Classes
{
    public class TW5Calculator30
    {
        public double X;

        public TW5Calculator30(double x30)
        {
            X = x30;
        }
        public bool CalculateA()
        {
            return X != 0;
        }
        public void DisplayResults30()
        {
            Console.WriteLine($"A = {CalculateA()}");
            Console.ReadLine();
        }
    }
}