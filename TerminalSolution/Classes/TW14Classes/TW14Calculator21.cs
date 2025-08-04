namespace TerminalSolution.Classes.TW14Classes
{
    public class TW14Calculator21
    {
        private int[,] array;

        public TW14Calculator21()
        {
            array = GenerateRandomMatrix(4, 6);
        }
        private int[,] GenerateRandomMatrix(int size, int size1)
        {
            Random random = new Random();
            int[,] matrix = new int[size, size1];
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size1; j++)
                {
                    matrix[i, j] = random.Next(0, 101);
                }
            }
            return matrix;
        }

        public (string Original, string Modified) CalculateA()
        {
            int[] resultArray = new int[array.GetLength(1)];
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    resultArray[i] += array[j, i];
                }
            }

            string original = "Исходная матрица:\n";
            original += MatrixToString(array);

            string modified = "Полученный массив сумм каждого столбца:\n";
            modified += string.Join(", ", resultArray);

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