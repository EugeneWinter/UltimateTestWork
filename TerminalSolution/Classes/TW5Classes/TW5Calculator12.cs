namespace TerminalSolution.Classes.TW5Classes
{
    public class TW5Calculator12
    {
        public double A { get; set; }

        public TW5Calculator12(double a12)
        {
            A = a12;
        }
        public bool CalculateA()
        {
            return A >= 100 && A <= 999 && A % 1 == 0;
        }
        public void DisplayResults12()
        {
            bool ResultA = CalculateA();

            Console.WriteLine($"A = {ResultA}");
            Console.ReadLine();
        }
    }
}
