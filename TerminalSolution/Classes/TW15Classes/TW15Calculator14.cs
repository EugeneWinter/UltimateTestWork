namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator14
    {
        private char[] array;

        public TW15Calculator14()
        {
            array = new char[15];
            InputArray();
        }

        public (string Original, string Modified) CalculateA()
        {
            int count = 0;
            char[] modifiedArray = (char[])array.Clone();
            for (int i = 0; i < modifiedArray.Length; i++)
            {
                if (modifiedArray[i] == ':')
                {
                    modifiedArray[i] = ';';
                    count++;
                }
            }
            string original = "Исходный массив:\n" + string.Join(", ", array);
            string modified = $"Измененный массив:\n{string.Join(", ", modifiedArray)}\nЗамен: {count}";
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