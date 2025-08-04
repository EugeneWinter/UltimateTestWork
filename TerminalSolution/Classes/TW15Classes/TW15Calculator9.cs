using System.Text.RegularExpressions;

namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator9
    {
        private string _text;

        public TW15Calculator9()
        {
            _text = "Artem ploho delaet zadaniya";
        }

        public (string Original, string Modified) CalculateA()
        {
            string pattern = @"\b[bB]\w*\b";
            MatchCollection matches = Regex.Matches(_text, pattern);

            string original = "Исходный текст:\n" + _text;
            string modified = $"Количество слов на 'b': {matches.Count}";

            return (original, modified);
        }
    }
}