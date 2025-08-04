namespace TerminalSolution.Classes.TW14Classes
{
    public class TW14Calculator4
    {
        private int[,] matrix;

        public TW14Calculator4()
        {
            matrix = GenerateRandomMatrix(5);
        }

        private int[,] GenerateRandomMatrix(int size)
        {
            Random random = new Random();
            int[,] matrix = new int[size, size];
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    matrix[i, j] = random.Next(-100, 100);
                }
            }
            return matrix;
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(matrix);

            int[] array = new int[5];
            int index = 0;
            for (int i = matrix.GetLength(0) - 1, j = 0; i >= 0; i--, j++)
            {
                array[i] = matrix[i, j];
            }

            string modified = "Наименьший элемент на побочной диагонали:\n";
            modified += array.Min();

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