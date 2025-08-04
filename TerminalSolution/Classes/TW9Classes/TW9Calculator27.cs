namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator27
    {
        public int A { get; set; }
        public int B { get; set; }

        public TW9Calculator27(int a, int b)
        {
            A = a;
            B = b;
        }
        private int MultiplyNumbers(int number)
        {
            int product = 1;
            while (number != 0)
            {
                int digit = number % 10;
                product *= digit;
                number /= 10;
            }
            return product;
        }
        public (int ProductA, int ProductB) CalculateA()
        {
            int productA = MultiplyNumbers(A);
            int productB = MultiplyNumbers(B);

            return (productA, productB);
        }
    }
}