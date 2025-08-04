namespace TerminalSolution.Classes.TW14Classes
{
    public class TW14Calculator8
    {
        private int[,] array;
        private int size;

        public TW14Calculator8()
        {
            Random random = new Random();
            size = random.Next(3, 11);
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
            int[] firstArray = new int[size];
            int[] secondArray = new int[size];
            int[] thirdArray = new int[size];
            int[] fourthArray = new int[size];
            int[] fifthArray = new int[size];
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);

            for (int i = 0; i < array.GetLength(0); i++)
            {
                firstArray[i] = array[0, i];
                secondArray[i] = array[1, i];
                thirdArray[i] = array[2, i];
                fourthArray[i] = array[3, i];
                fifthArray[i] = array[4, i];
            }
            int proizv = firstArray.Min() * secondArray.Min() * thirdArray.Min() * fourthArray.Min() * fifthArray.Min();

            string modified = $"Произведение минимальных элементов всех столбцов:\n";
            modified += proizv;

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