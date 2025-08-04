namespace TerminalSolution.Classes.TW14Classes
{
    public class TW14Calculator13
    {
        private int[,] array;
        private int rows;
        private int cols;

        public TW14Calculator13()
        {
            Random random = new Random();
            rows = random.Next(3, 6);
            cols = random.Next(3, 6);
            array = GenerateRandomMatrix(rows, cols);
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

        private int[] Calculator(int[,] array)
        {
            int[] num = new int[cols];
            for (int j = 0; j < cols; j++)
            {
                int max = array[0, j];
                for (int i = 1; i < rows; i++)
                {
                    if (array[i, j] > max)
                    {
                        max = array[i, j];
                    }
                }
                num[j] = max;
            }
            return num;
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);
            string modified = $"Максимальные элементы каждого столбца:";
            modified += string.Join(", ", Calculator(array));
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