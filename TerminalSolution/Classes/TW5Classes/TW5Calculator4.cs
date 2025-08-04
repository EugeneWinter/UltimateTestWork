namespace TerminalSolution.Classes.TW5Classes
{
    public class TW5Calculator4
    {
        public double A { get; set; }


        public TW5Calculator4(double a4)
        {
            A = a4;
        }
        public bool CalculateA()
        {
            return A % 2 == 0 || A % 3 == 0;
        }
        public void DisplayResults4()
        {
            bool ResultA = CalculateA();

            Console.WriteLine($"A = {ResultA}");
            Console.ReadLine();
        }
    }
}
