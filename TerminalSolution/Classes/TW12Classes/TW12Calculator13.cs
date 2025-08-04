namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator13
    {
        private int[,] matrix;
        private int size;

        public TW12Calculator13()
        {
            Random random = new Random();
            size = random.Next(3, 6);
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

            int[,] mirroredMatrix = (int[,])matrix.Clone();

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size - i - 1; j++)
                {
                    int temp = mirroredMatrix[i, j];
                    mirroredMatrix[i, j] = mirroredMatrix[size - j - 1, size - i - 1];
                    mirroredMatrix[size - j - 1, size - i - 1] = temp;
                }
            }

            string modified = "Матрица после отражения относительно побочной диагонали:\n";
            modified += MatrixToString(mirroredMatrix);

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