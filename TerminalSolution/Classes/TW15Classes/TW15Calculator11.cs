namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator11
    {
        private char[] array;

        public TW15Calculator11()
        {
            array = new char[15];
            InputArray();
        }

        public (string Original, string Modified) CalculateA()
        {
            int count = array.Count(c => c == '*' || c == ',' || c == '.');
            string original = "Исходный массив:\n" + string.Join(", ", array);
            string modified = $"Символов '*', ',', '.': {count}";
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