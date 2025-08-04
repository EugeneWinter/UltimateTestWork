namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator19
    {
        private char[] array;

        public TW15Calculator19()
        {
            array = new char[15];
            InputArray();
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходный массив:\n" + string.Join(", ", array);

            int open = array.Count(c => c == '[');
            int close = array.Count(c => c == ']');
            bool isBalanced = open == close;

            string modified = $"Открывающихся скобок: {open}\n" +
                            $"Закрывающихся скобок: {close}\n" +
                            $"Баланс: {(isBalanced ? "Да" : "Нет")}";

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