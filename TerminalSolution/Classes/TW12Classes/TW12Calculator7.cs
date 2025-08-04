namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator7
    {
        private int[,] matrix;
        private int rows;
        private int cols;
        private int k;

        public TW12Calculator7()
        {
            Random random = new Random();
            rows = random.Next(3, 6);
            cols = random.Next(3, 6);
            matrix = GenerateRandomMatrix(rows, cols);
            k = random.Next(0, 101);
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
            original += $"\nИскомое значение k: {k}\n";

            string modified = "";
            for (int i = 0; i < rows; i++)
            {
                int[] rowWithBarrier = new int[cols + 1];
                for (int j = 0; j < cols; j++)
                {
                    rowWithBarrier[j] = matrix[i, j];
                }
                rowWithBarrier[cols] = k;

                int index = 0;
                while (rowWithBarrier[index] != k)
                {
                    index++;
                }

                if (index < cols)
                {
                    modified += $"Строка {i + 1}: Элемент {k} найден в столбце {index + 1}\n";
                }
                else
                {
                    modified += $"Строка {i + 1}: Элемент {k} не найден\n";
                }
            }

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