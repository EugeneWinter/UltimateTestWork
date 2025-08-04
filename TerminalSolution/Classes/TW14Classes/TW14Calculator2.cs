namespace TerminalSolution.Classes.TW14Classes
{
    public class TW14Calculator2
    {
        private int[,] array;

        public TW14Calculator2()
        {
            array = GenerateRandomMatrix(7);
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
        private int Sum(int[,] array)
        {
            int sum = 0;
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    if (array[i, j] < 0 && array[i, j] % 2 != 0)
                    {
                        sum += Math.Abs(array[i, j]);
                    }
                }
            }
            return sum;
        }
        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);
            string modified = $"Сумма модулей:\n";
            modified += Sum(array);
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