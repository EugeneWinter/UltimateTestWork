namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator12
    {
        private int[,] matrix;
        private int rows;
        private int cols;

        public TW12Calculator12()
        {
            Random random = new Random();
            rows = random.Next(3, 6);
            cols = random.Next(3, 6);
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

            int maxElement = int.MinValue;
            int maxRowIndex = -1;
            int maxColIndex = -1;

            for (int j = 0; j < cols; j++)
            {
                bool isAscending = true;
                bool isDescending = true;

                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, j] > matrix[i - 1, j])
                    {
                        isDescending = false;
                    }
                    if (matrix[i, j] < matrix[i - 1, j])
                    {
                        isAscending = false;
                    }
                }

                if (isAscending || isDescending)
                {
                    for (int i = 0; i < rows; i++)
                    {
                        if (matrix[i, j] > maxElement)
                        {
                            maxElement = matrix[i, j];
                            maxRowIndex = i;
                            maxColIndex = j;
                        }
                    }
                }
            }

            string modified = $"Максимальный элемент в упорядоченных столбцах: {maxElement}\n";
            modified += $"Индексы элемента: [{maxRowIndex + 1}, {maxColIndex + 1}]";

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