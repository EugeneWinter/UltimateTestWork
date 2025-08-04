namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator10
    {
        private int[,] matrix;
        private int rows;
        private int cols;

        public TW12Calculator10()
        {
            rows = 5;
            cols = 10;
            matrix = GenerateRandomMatrix(rows, cols);
        }

        private int[,] GenerateRandomMatrix(int rows, int cols)
        {
            Random random = new Random();
            int[,] matrix = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = random.Next(0, 101);
                }
            }
            return matrix;
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(matrix);

            int count = 0;
            for (int j = 0; j < cols; j++)
            {
                bool isMonotonic = true;
                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, j] >= matrix[i - 1, j])
                    {
                        isMonotonic = false;
                        break;
                    }
                }

                if (isMonotonic)
                {
                    count++;
                }
            }

            string modified = $"Количество столбцов с монотонно убывающими элементами: {count}";
            return (original, modified);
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