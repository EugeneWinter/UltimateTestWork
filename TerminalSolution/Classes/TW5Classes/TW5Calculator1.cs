namespace TerminalSolution.Classes.TW5Classes
{
    public class TW5Calculator1
    {
        public bool A {  get; set; }
        public bool B { get; set; }
        public bool C { get; set; }


        public TW5Calculator1(bool a, bool b, bool c) 
        {
            A = a;
            B = b;
            C = c;
        }
        public bool CalculateA()
        { 
            return (A || !A && B) || C; 
        }
        public bool CalculateB() 
        {
            return !A || A && (B || C);
        }
        public bool CalculateC() 
        {
            return (A || B && !C) && C;
        }
        public void DisplayResults1() 
        {
            bool ResultA = CalculateA();
            bool ResultB = CalculateB();
            bool ResultC = CalculateC();

            Console.WriteLine($"A = {ResultA}");
            Console.WriteLine($"B = {ResultB}");
            Console.WriteLine($"C = {ResultC}");
            Console.ReadLine();
        }
    }
}
