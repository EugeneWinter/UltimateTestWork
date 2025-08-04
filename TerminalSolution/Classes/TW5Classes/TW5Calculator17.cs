namespace TerminalSolution.Classes.TW5Classes
{
    public class TW5Calculator17
    {
        public bool A { get; set; }
        public bool B { get; set; }
        public bool C { get; set; }

        public TW5Calculator17(bool a, bool b, bool c)
        {
            A = a;
            B = b;
            C = c;
        }

        public bool CalculateA()
        {
            return A && !B || C;
        }

        public bool CalculateB()
        {
            return A && (!B || C);
        }

        public bool CalculateC()
        {
            return A || (!B && C);
        }
    }
}