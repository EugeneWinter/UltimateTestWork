namespace TerminalSolution.Classes.TW8Classes
{
    public class TW8Calculator20
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }

        public TW8Calculator20(double a, double b, double c)
        {
            A = a;
            B = b;
            C = c;
        }

        public string CalculateA()
        {
            if (A == B && B == C)
                return "Равносторонний";
            else if (A == B || B == C || A == C)
                return "Равнобедренный";
            else
                return "Простой";
        }
    }
}