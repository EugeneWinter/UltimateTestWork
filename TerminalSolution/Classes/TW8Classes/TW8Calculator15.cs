namespace TerminalSolution.Classes.TW8Classes
{
    public class TW8Calculator15
    {
        public double X { get; set; }
        public double Y { get; set; }

        public TW8Calculator15(double x, double y)
        {
            X = x;
            Y = y;
        }

        public bool CalculateA()
        {
            return X > 0 && Y < 0;
        }
    }
}