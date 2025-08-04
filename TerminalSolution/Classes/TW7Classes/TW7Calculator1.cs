namespace TerminalSolution.Classes.TW7Classes
{
    public class TW7Calculator1
    {
        public double A {  get; set; }
        public double B { get; set; }


        public TW7Calculator1(double a, double b) 
        {
            A = a;
            B = b;

        }
        public bool CalculateA()
        {
            return Math.Pow(A, 2) + Math.Pow(B, 2) > Math.Pow(A + B, 2);
        }
    }
}
