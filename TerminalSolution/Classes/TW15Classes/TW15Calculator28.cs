using System.Text;

namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator28
    {
        private char[] array;
        public TW15Calculator28()
        {
            array = GenerateRandomArray(12);
        }
        private char[] GenerateRandomArray(int chars)
        {
            Random random = new Random();
            char[] matrix = new char[chars];
            for (int i = 0; i < chars; i++)
            {
                matrix[i] = (char)random.Next(33, 127);
            }
            return matrix;
        }
        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходный массив:\n";
            original += string.Join(", ", array);
            for (int i = 0; i < array.GetLength(0); i++)
            {
                if (array[i] == '.')
                {
                    array[i] = '…';
                }
            }
            string modified = $"Полученный массив:\n";
            modified += string.Join(", ", array);
            return (original, modified);
        }
    }
}