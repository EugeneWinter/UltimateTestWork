namespace TerminalSolution.Classes.TW7Classes
{
    public class TW7Calculator11
    {
        public int AI { get; set; }

        public TW7Calculator11(int ai)
        {
            AI = ai;
        }
        public double CalculateA()
        {
            if (AI > 0) 
            {
                if (AI % 2 == 0)
                {
                    return 1;
                }
                else if (AI % 10 == 3)
                {
                    return 2;
                }
                else return 0;
            }
            else return 0;
        }
    }
}
