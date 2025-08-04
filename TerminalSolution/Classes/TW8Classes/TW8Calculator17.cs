namespace TerminalSolution.Classes.TW8Classes
{
    public class TW8Calculator17
    {
        public double X { get; set; }
        public double Y { get; set; }

        public TW8Calculator17(double x, double y)
        {
            X = x;
            Y = y;
        }

        public bool CalculateA()
        {
            return X > 0 && Y > 0;
        }
    }
}