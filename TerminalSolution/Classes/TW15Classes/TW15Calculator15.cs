namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator15
    {
        private char[] array;

        public TW15Calculator15()
        {
            array = new char[15];
            InputArray();
        }

        public (string Original, string Modified) CalculateA()
        {
            char[] filtered = array.Where(c => c != ':').ToArray();
            int count = array.Length - filtered.Length;
            string original = "Исходный массив:\n" + string.Join(", ", array);
            string modified = $"Очищенный массив:\n{string.Join(", ", filtered)}\nУдалено: {count}";
            return (original, modified);
        }

        private void InputArray()
        {
            Random random = new Random();
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = (char)random.Next(32, 127);
            }
        }
    }
}