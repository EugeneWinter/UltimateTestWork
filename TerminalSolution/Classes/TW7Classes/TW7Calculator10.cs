namespace TerminalSolution.Classes.TW7Classes
{
    public class TW7Calculator10
    {
        public double K { get; set; }
        public double L { get; set; }
        public double M { get; set; }




        public TW7Calculator10(double k, double l, double m)
        {
            K = k;
            L = l;
            M = m;
        }
        public double[] CalculateA()
        {
            double[] arr = { K, L, M };
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > 0)
                    arr[i] = Math.Pow(arr[i], 3);
                else arr[i] = 0;
            }
            return arr;
        }
    }
}
