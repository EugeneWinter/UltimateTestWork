namespace TerminalSolution.Classes.TW7Classes
{
    public class TW7Calculator19
    {
        public int A { get; set; }
        public int B { get; set; }
        public int C { get; set; }

        public TW7Calculator19(int ai, int bi, int ci)
        {
            A = (int)Math.Pow(ai, 2);
            B = (int)Math.Pow(bi, 2);
            C = (int)Math.Pow(ci, 2);
        }
        public bool CalculateA()
        {
            return C == A + B || A == C + B || B == A + C;
        }
    }
}