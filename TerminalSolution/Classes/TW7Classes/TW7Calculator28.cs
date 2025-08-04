namespace TerminalSolution.Classes.TW7Classes
{
    public class TW7Calculator28
    {
        public double A { get; set; }


        public TW7Calculator28(double a)
        {
            A = a;
        }
        public bool CalculateA()
        {
            while (A > 360)
            {
                A -= 360;
            }
            return A > 0 && A < 180;
        }
    }
}
