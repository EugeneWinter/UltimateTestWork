namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator10
    {
        private char[] symbols = { 'a', 'r', 't', 'k', 'b', 'r', 't', 's' };

        public (string Original, string Modified) CalculateA()
        {
            int count = symbols.Count(c => c == 'r' || c == 'k' || c == 't');

            string original = "Исходный массив:\n" + string.Join(", ", symbols);
            string modified = $"Букв 'r', 'k', 't': {count}";

            return (original, modified);
        }
    }
}