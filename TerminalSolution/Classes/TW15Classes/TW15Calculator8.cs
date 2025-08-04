namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator8
    {
        private char[] symbols = { 'a', 'b', 'c', ':', 'd', 'e' };

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходный массив:\n" + string.Join(", ", symbols);
            int colonIndex = Array.IndexOf(symbols, ':');
            string modified = colonIndex == -1 ? "Двоеточие не найдено"
                                              : $"Символов перед ':': {colonIndex}";
            return (original, modified);
        }
    }
}