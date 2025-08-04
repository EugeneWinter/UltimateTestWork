namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator13
    {
        private char[] array;

        public TW15Calculator13()
        {
            array = new char[15];
            InputArray();
        }

        public (string Original, string Modified) CalculateA()
        {
            string str = new string(array);
            int count = 0;
            int index = 0;
            while ((index = str.IndexOf("abc", index)) != -1)
            {
                count++;
                index += 3;
            }
            string original = "Исходный массив:\n" + str;
            string modified = $"Вхождений 'abc': {count}";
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