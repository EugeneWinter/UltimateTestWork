namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator16
    {
        private char[] array;

        public TW15Calculator16()
        {
            array = new char[15];
            InputArray();
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = new string(array);
            string modified = original;

            int start = modified.IndexOf('(');
            int end = modified.IndexOf(')');

            if (start != -1 && end != -1 && start < end)
            {
                modified = modified.Remove(start, end - start + 1);
            }

            return ($"Исходная строка: {original}", $"Результат: {modified}");
        }

        private void InputArray()
        {
            Random random = new Random();
            do
                for (int i = 0; i < array.Length; i++)
                {
                    array[i] = (char)random.Next(32, 127);
                }
            while (!array.Contains('(') || array.Contains(')'));
        }
    }
}