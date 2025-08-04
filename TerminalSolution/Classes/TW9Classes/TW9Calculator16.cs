namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator16
    {
        public double DA { get; set; }
        public double DB { get; set; }
        public int N { get; set; }

        public TW9Calculator16(double da, double db, int n)
        {
            DA = da;
            DB = db;
            N = n;
            if (DA >= DB)
            {
                throw new ArgumentException("A должно быть меньше B");
            }
            if (N <= 2)
            {
                throw new ArgumentException("N должно быть больше 2");
            }
        }

        public double CalculateH()
        {
            return (DB - DA) / (N - 1);
        }

        public List<double> CalculatePoints()
        {
            double h = CalculateH();
            List<double> points = new List<double>();
            for (int i = 0; i < N; i++)
            {
                points.Add(DA + i * h);
            }
            return points;
        }
    }
}