namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator12
    {
        private char[] array;

        public TW15Calculator12()
        {
            array = new char[15];
            InputArray();
        }

        public (string Original, string Modified) CalculateA()
        {
            int index = Array.IndexOf(array, '#');
            int count = index == -1 ? 0 : array.Length - index - 1;
            string original = "Исходный массив:\n" + string.Join(", ", array);
            string modified = $"Символов после '#': {count}";
            return (original, modified);
        }

        private void InputArray()
        {
            Random random = new Random();
            do
                for (int i = 0; i < array.Length; i++)
                {
                    array[i] = (char)random.Next(32, 127);
                }
            while (!array.Contains('#'));
        }
    }
}