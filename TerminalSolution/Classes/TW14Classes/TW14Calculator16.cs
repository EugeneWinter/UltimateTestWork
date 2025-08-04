namespace TerminalSolution.Classes.TW14Classes
{
    public class TW14Calculator16
    {
        private int[,] array;
        private int size;

        public TW14Calculator16()
        {
            Random random = new Random();
            size = random.Next(3, 6);
            array = GenerateRandomMatrix(size);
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
            original += MatrixToString(array);
            string modified = $"Произведение 1 строки:\n";
            modified += Calculate(array);
            return (original, modified);
        }

        private int Calculate(int[,] array)
        {
            int q = 1;
            for (int i = 0; i < array.GetLength(0); i++)
            {
                q *= array[0, i];
            }
            return q;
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