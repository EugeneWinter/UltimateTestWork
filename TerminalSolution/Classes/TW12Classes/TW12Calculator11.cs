namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator11
    {
        private int[,] matrix;
        private int rows;
        private int cols;

        public TW12Calculator11()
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
            HashSet<int> usedNumbers = new HashSet<int>();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    int number;
                    do
                    {
                        number = random.Next(0, 101);
                    } while (usedNumbers.Contains(number));

                    usedNumbers.Add(number);
                    matrix[i, j] = number;
                }
            }
            return matrix;
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(matrix);

            int maxOfMin = int.MinValue;
            int maxRowIndex = -1;
            int maxColIndex = -1;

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

                if (minInRow > maxOfMin)
                {
                    maxOfMin = minInRow;
                    maxRowIndex = i;
                    maxColIndex = minColIndex;
                }
            }

            string modified = $"Элемент с наибольшим значением среди минимальных элементов строк: {maxOfMin}\n";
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