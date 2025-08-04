namespace TerminalSolution.Classes.TW14Classes
{
    public class TW14Calculator29
    {
        private int[,] array;
        private int size;
        private int size1;

        public TW14Calculator29()
        {
            Random random = new Random();
            size = random.Next(3, 6);
            size1 = random.Next(3, 6);
            array = GenerateRandomMatrix(size, size1);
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
            int minIndex = resultArray
                .Select((value, index) => new { Value = value, Index = index })
                .OrderBy(x => x.Value)
                .First()
                .Index;
            int[] resultResultArray = new int[array.GetLength(1)];
            for (int i = 0; i < array.GetLength(1); i++)
            {
                resultResultArray[i] = array[minIndex, i];
            }
            int arrayLength = array.GetLength(0);
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);
            string modified = "Столбец с наименьшей суммой:\n";
            modified += string.Join(", ", resultResultArray);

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