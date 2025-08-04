namespace TerminalSolution.Classes.TW14Classes
{
    public class TW14Calculator14
    {
        private int[,] array;
        private int rows;
        private int cols;

        public TW14Calculator14()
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

        private (int, int) Min(int[,] array)
        {
            int minValue = array[0, 0];
            int minRow = 0;
            int minCol = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (array[i, j] < minValue)
                    {
                        minValue = array[i, j];
                        minRow = i;
                        minCol = j;
                    }
                }
            }

            return (minRow, minCol);
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);
            string modified = $"Индексы первого наименьшего элемента массива:\n";
            modified += $"Строка: {Min(array).Item1}, столбец: {Min(array).Item2}";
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