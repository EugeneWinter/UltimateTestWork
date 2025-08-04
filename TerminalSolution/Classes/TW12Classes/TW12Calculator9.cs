namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator9
    {
        private int[,] matrix;
        private int size;

        public TW12Calculator9()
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

            int[] lastElements = new int[size];
            for (int i = 0; i < size; i++)
            {
                lastElements[i] = matrix[i, size - 1];
            }

            int[] sortedIndices = CountingSort(lastElements);

            int[,] sortedMatrix = new int[size, size];
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    sortedMatrix[i, j] = matrix[sortedIndices[i], j];
                }
            }

            string modified = "Матрица после перестановки строк:\n";
            modified += MatrixToString(sortedMatrix);

            return (original, modified);
        }

        private int[] CountingSort(int[] array)
        {
            int max = array.Max();
            int min = array.Min();
            int range = max - min + 1;

            int[] count = new int[range];
            int[] output = new int[array.Length];

            for (int i = 0; i < array.Length; i++)
            {
                count[array[i] - min]++;
            }

            for (int i = count.Length - 1; i > 0; i--)
            {
                count[i - 1] += count[i];
            }

            for (int i = array.Length - 1; i >= 0; i--)
            {
                output[count[array[i] - min] - 1] = i;
                count[array[i] - min]--;
            }

            return output;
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