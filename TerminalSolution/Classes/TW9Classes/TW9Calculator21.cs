namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator21
    {
        public List<int> Calculate()
        {
            List<int> squares = new List<int>();
            for (int i = 11; i <= 99; i++)
            {
                squares.Add(i * i);
            }
            return squares;
        }
    }
}