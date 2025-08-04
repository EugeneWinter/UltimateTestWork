namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator8
    {
        private int[,] matrix;
        private int size;

        public TW12Calculator8()
        {
            size = 3;
            matrix = GenerateRandomMatrix(size);
        }

        private int[,] GenerateRandomMatrix(int size)
        {
            Random random = new Random();
            int[,] matrix = new int[size, size];
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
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

            int minSum = int.MaxValue;
            int minSumRowIndex = -1;

            for (int i = 0; i < size; i++)
            {
                int rowSum = 0;
                for (int j = 0; j < size; j++)
                {
                    rowSum += matrix[i, j];
                }

                if (rowSum < minSum)
                {
                    minSum = rowSum;
                    minSumRowIndex = i;
                }
            }

            string modified = $"Строка с минимальной суммой: {minSumRowIndex + 1}, Сумма: {minSum}\n";

            int[,] modifiedMatrix = (int[,])matrix.Clone();
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    modifiedMatrix[i, j] *= minSum;
                }
            }

            modified += "\nМатрица после умножения на минимальную сумму:\n";
            modified += MatrixToString(modifiedMatrix);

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