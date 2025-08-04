namespace TerminalSolution.Classes.TW14Classes
{
    public class TW14Calculator6
    {
        private int[,] array;

        public TW14Calculator6()
        {
            array = GenerateRandomMatrix(4, 3);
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
            int[] firstArray = new int[5];
            int[] secondArray = new int[5];
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);

            for (int i = 0; i < array.GetLength(0); i++)
            {
                firstArray[i] = array[i, 0];
                secondArray[i] = array[i, 2];
            }
            int maxIndex1 = firstArray.Select((value, index) => new { Value = value, Index = index }).OrderByDescending(x => x.Value).First().Index;
            int maxIndex2 = secondArray.Select((value, index) => new { Value = value, Index = index }).OrderByDescending(x => x.Value).First().Index;
            (array[0, maxIndex1], array[2, maxIndex2]) = (array[2, maxIndex2], array[0, maxIndex1]);

            string modified = $"Полученная матрица:\n";
            modified = MatrixToString(array);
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