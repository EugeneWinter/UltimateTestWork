namespace TerminalSolution.Classes.TW14Classes
{
    public class TW14Calculator5
    {
        private int[,] array;

        public TW14Calculator5()
        {
            array = GenerateRandomMatrix(5, 4);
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

        private int[,] SortLastRow(int[,] array)
        {
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);
            int lastRowIndex = rows - 1;

            int[] lastRow = new int[cols];
            for (int i = 0; i < cols; i++)
            {
                lastRow[i] = array[lastRowIndex, i];
            }

            Array.Sort(lastRow);
            Array.Reverse(lastRow);

            for (int i = 0; i < cols; i++)
            {
                array[lastRowIndex, i] = lastRow[i];
            }
            return array;
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);
            string modified = $"Полученная матрица:\n";
            modified += MatrixToString(SortLastRow(array));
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