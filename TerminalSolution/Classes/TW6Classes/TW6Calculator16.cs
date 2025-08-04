namespace TerminalSolution.Classes.TW6Classes
{
    public class TW6Calculator16
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }
        public double D { get; set; }

        public TW6Calculator16(double a, double b, double c, double d)
        {
            A = a; 
            B = b; 
            C = c; 
            D = d;
        }
        public bool CalculateA()
        {
            int counter = 0;
            List<double> nums = new List<double>() { A, B, C, D };
            foreach (double i in nums)
            {
                if (i % 2 == 0)
                    counter++;
            }
            return counter == 2;
        }
    }
}
