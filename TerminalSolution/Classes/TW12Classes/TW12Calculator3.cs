namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator3
    {
        private int[,] array;
        private int rows;
        private int cols;

        public TW12Calculator3()
        {
            Random random = new Random();
            rows = random.Next(2, 6);
            cols = random.Next(2, 6);
            array = GenerateRandomArray(rows, cols);
        }

        private int[,] GenerateRandomArray(int rows, int cols)
        {
            Random random = new Random();
            int[,] array = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    array[i, j] = random.Next(-100, 100);
                }
            }
            return array;
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходный массив:\n";
            original += ArrayToString(array);

            int[,] modifiedArray = (int[,])array.Clone();
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    modifiedArray[i, j] = modifiedArray[i, j] * -3;
                }
            }

            string modified = "Массив после преобразования (увеличение в 3 раза и смена знака):\n";
            modified += ArrayToString(modifiedArray);

            return (original, modified);
        }

        private string ArrayToString(int[,] array)
        {
            string result = "";
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    result += $"{array[i, j],6}";
                }
                result += "\n";
            }
            return result;
        }
    }
}