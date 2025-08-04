namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator19
    {
        private int[,] array;
        private int rows;
        private int cols;

        public TW12Calculator19()
        {
            Random random = new Random();
            rows = random.Next(3, 6);
            cols = random.Next(3, 6);
            array = new int[rows, cols];
        }

        public (string Original, string Modified) CalculateA()
        {
            int num = 0;
            for (int i = 0; i < rows + cols - 1; i++)
            {
                for (int j = 0; j < rows; j++)
                {
                    int k = i - j;
                    if (k >= 0 && k < cols)
                    {
                        array[j, k] = num++;
                    }
                }
            }

            string original = "Исходная матрица:\n";
            original += MatrixToString(array);

            return (original, "");
        }

        private string MatrixToString(int[,] matrix)
        {
            string result = "";
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    result += $"{matrix[i, j],6}";
                }
                result += "\n";
            }
            return result;
        }
    }
}