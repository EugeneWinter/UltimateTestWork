namespace TerminalSolution.Classes.TW6Classes
{
    public class TW6Calculator8
    {
        public int N { get; set; }


        public TW6Calculator8(double n)
        {
            N = Convert.ToInt32(n);
        }
        public bool CalculateA()
        {
            return N % 3 != 0 && N % 7 == 0 && N % 10 == 0;
        }
    }
}
