namespace TerminalSolution.Classes.TW5Classes
{
    public class TW5Calculator23
    {
        public double A { get; set; }

        public TW5Calculator23(double a23)
        {
            A = a23;
        }
        public bool CalculateA()
        {
            return !(A > -10 && A < -1) || !(A > 2 && A < 15);
        }
        public void DisplayResults23()
        {
            bool ResultA = CalculateA();

            Console.WriteLine($"A = {ResultA}");
            Console.ReadLine();
        }
    }
}
