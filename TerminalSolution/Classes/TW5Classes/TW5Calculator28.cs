namespace TerminalSolution.Classes.TW5Classes
{
    public class TW5Calculator28
    {
        public double X;

        public TW5Calculator28(double x28)
        {
            X = x28;
        }
        public bool CalculateA()
        {
            return X != 3;
        }
        public void DisplayResults28()
        {
            Console.WriteLine($"A = {CalculateA()}");
            Console.ReadLine();
        }
    }
}