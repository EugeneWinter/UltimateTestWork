namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator4
    {
        private int[,] matrix;
        private int size;

        public TW12Calculator4()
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
                    matrix[i, j] = random.Next(-100, 100);
                }
            }
            return matrix;
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(matrix);

            int[] array = new int[size * (size - 1) / 2];
            int index = 0;
            for (int i = 1; i < size; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    array[index++] = matrix[i, j];
                }
            }

            string modified = "Массив до сортировки:\n";
            modified += string.Join(" ", array) + "\n";

            int[] sortedArray = (int[])array.Clone();
            Array.Sort(sortedArray);

            modified += "Массив после сортировки:\n";
            modified += string.Join(" ", sortedArray);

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