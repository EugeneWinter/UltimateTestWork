namespace TerminalSolution.Classes.TW7Classes
{
    public class TW7Calculator27
    {
        public double A { get; set; }


        public TW7Calculator27(double a)
        {
            A = a;
        }
        public double CalculateA()
        {
            if (A >= 0 && A < 12) return 1;
            else if (A >=12 && A < 24) return 2;
            else return 0;
        }
    }
}
