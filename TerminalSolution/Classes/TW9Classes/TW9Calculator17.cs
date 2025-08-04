namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator17
    {
        public double A { get; set; }
        public double B { get; set; }
        public int N { get; set; }

        public TW9Calculator17(double a, double b, int n)
        {
            A = a;
            B = b;
            N = n;
            if (A >= B)
            {
                throw new ArgumentException("A должно быть меньше B");
            }
            if (N <= 2)
            {
                throw new ArgumentException("N должно быть больше 2");
            }
        }

        public List<double> CalculateFValues()
        {
            double h = (B - A) / (N - 1);
            List<double> fValues = new List<double>();
            for (int i = 0; i < N; i++)
            {
                double x = A + i * h;
                fValues.Add(1 - Math.Sin(x));
            }
            return fValues;
        }
    }
}