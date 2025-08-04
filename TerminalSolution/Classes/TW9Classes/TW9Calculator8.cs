namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator8
    {
        public double A { get; set; }

        public TW9Calculator8(double a)
        {
            A = a;
        }

        public double CalculateA()
        {
            double b = 0;
            int c = 1;
            while (b < A)
            {
                b += b / c;
                c++;
            }
            return c;
        }
        public double CalculateB()
        {
            double b = 0;
            int c = 1;
            while (b < A)
            {
                b += b / c;
                c++;
            }
            return b;
        }
    }
}