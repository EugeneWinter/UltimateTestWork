namespace TerminalSolution.Classes.TW8Classes
{
    public class TW8Calculator3
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double R { get; set; }

        public TW8Calculator3(double x, double y, double r)
        {
            X = x;
            Y = y;
            R = r;
        }

        public bool CalculateA()
        {
            return X * X + Y * Y <= R * R;
        }
    }
}