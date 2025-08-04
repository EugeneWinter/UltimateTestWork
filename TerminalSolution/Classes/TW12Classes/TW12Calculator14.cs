namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator14
    {
        private int[,] matrix;
        private int rows;
        private int cols;

        public TW12Calculator14()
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

            for (int i = 0; i < rows; i++)
            {
                int minInRow = matrix[i, 0];
                int minColIndex = 0;

                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] < minInRow)
                    {
                        minInRow = matrix[i, j];
                        minColIndex = j;
                    }
                }

                int temp = matrix[i, 0];
                matrix[i, 0] = matrix[i, minColIndex];
                matrix[i, minColIndex] = temp;
            }

            string modified = "Матрица после перестановки наименьших элементов строк в первый столбец:\n";
            modified += MatrixToString(matrix);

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