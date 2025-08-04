namespace TerminalSolution.Classes.TW14Classes
{
    public class TW14Calculator11
    {
        private int[,] array;
        private int rows;
        private int cols;

        public TW14Calculator11()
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

        private (int, int) Count(int[,] array)
        {
            int evenCount = 0;
            int oddCount = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (array[i, j] % 2 == 0)
                    {
                        evenCount++;
                    }
                    else
                    {
                        oddCount++;
                    }
                }
            }
            return (evenCount, oddCount);
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);
            string modified = $"Кол-во нечётных элементов:";
            modified += Count(array).Item1;
            modified = $"Кол-во чётных элементов:";
            modified += Count(array).Item2;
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