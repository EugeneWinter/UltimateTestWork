namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator22
    {
        public List<double> Calculate(List<double> xValues)
        {
            List<double> results = new List<double>();
            foreach (double x in xValues)
            {
                double r;
                if (0 < x && x < 3.14)
                {
                    r = Math.Sin(x);
                }
                else if (-3.14 <= x && x < 0)
                {
                    r = Math.Pow(x, 3);
                }
                else if (x < -2 * 3.14 || x > 2 * 3.14)
                {
                    r = Math.Pow(x, 2);
                }
                else
                {
                    r = 0;
                }
                results.Add(r);
            }
            return results;
        }
    }
}