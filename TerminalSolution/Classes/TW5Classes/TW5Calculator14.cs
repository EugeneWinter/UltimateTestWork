namespace TerminalSolution.Classes.TW5Classes
{
    public class TW5Calculator14
    {
        public double A { get; set; }

        public TW5Calculator14(double a14)
        {
            A = a14;
        }
        public bool CalculateA()
        {
            return A % 3 != 0 && A % 10 == 0;
        }
        public void DisplayResults14()
        {
            bool ResultA = CalculateA();

            Console.WriteLine($"A = {ResultA}");
            Console.ReadLine();
        }
    }
}
