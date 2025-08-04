namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator18
    {
        private char[] array;

        public TW15Calculator18()
        {
            array = new char[15];
            InputArray();
        }

        public (string Original, string Modified) CalculateA()
        {
            var original = "Исходный массив:\n" + string.Join(", ", array);

            var uniqueChars = array
                .Where(c => array.Count(x => x == c) == 1)
                .ToArray();

            var modified = "Уникальные символы:\n" + string.Join(", ", uniqueChars);

            return (original, modified);
        }

        private void InputArray()
        {
            Random random = new Random();
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = (char)random.Next('a', 'z' + 1);
            }
        }
    }
}