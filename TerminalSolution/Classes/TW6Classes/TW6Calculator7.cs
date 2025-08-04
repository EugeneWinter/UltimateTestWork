namespace TerminalSolution.Classes.TW6Classes
{
    public class TW6Calculator7
    {
        public int N { get; set; }


        public TW6Calculator7(double n)
        {
            N = Convert.ToInt32(n);
        }
        public bool CalculateA()
        {
            return N % 2 == 0 && N % 7 == 0 && N % 11 != 0 && N % 13 != 0;
        }
    }
}
