namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator6
    {
        private int[,] matrix;
        private int rows;
        private int cols;

        public TW12Calculator6()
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

            HashSet<int> firstRowSet = new HashSet<int>();
            for (int j = 0; j < cols; j++)
            {
                firstRowSet.Add(matrix[0, j]);
            }

            int similarRowsCount = 0;
            for (int i = 0; i < rows; i++)
            {
                HashSet<int> currentRowSet = new HashSet<int>();
                for (int j = 0; j < cols; j++)
                {
                    currentRowSet.Add(matrix[i, j]);
                }

                if (firstRowSet.SetEquals(currentRowSet))
                {
                    similarRowsCount++;
                }
            }

            string modified = $"Количество строк, похожих на первую строку: {similarRowsCount}";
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