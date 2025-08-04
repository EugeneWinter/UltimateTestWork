namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator17
    {
        private char[] array;

        public TW15Calculator17()
        {
            array = new char[15];
            InputArray();
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходный массив:\n" + string.Join(", ", array);

            int index = Array.IndexOf(array, '$');
            string modified;

            if (index == -1)
            {
                modified = "Символ '$' не найден";
            }
            else
            {
                modified = $"Символов до '$': {index}, после '$': {array.Length - index - 1}";
            }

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
            while (!array.Contains('$'));
        }
    }
}