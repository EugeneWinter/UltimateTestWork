namespace TerminalSolution.Classes.TW8Classes
{
    public class TW8Calculator24
    {
        public int A { get; set; }
        public int B { get; set; }
        public int C { get; set; }

        public TW8Calculator24(int a, int b, int c)
        {
            A = a;
            B = b;
            C = c;
        }

        public int CalculateA()
        {
            return Math.Max(Math.Max(A, B), C);
        }
    }
}