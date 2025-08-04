namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator2
    {
        public int A { get; set; }
        public int B { get; set; }

        public TW9Calculator2(int a, int b)
        {
            A = a;
            B = b;

            if (A >= B)
            {
                throw new ArgumentException("А должно быть меньше В");
            }
        }

        public List<int> CalculateA()
        {
            List<int> numbers = new List<int>();
            for (int i = B; i > A; i--)
            {
                numbers.Add(i);
            }
            return numbers;
        }
        public int CalculateB()
        {
            return B - A;
        }
    }
}