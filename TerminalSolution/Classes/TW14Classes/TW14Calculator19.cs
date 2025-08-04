namespace TerminalSolution.Classes.TW14Classes
{
    public class TW14Calculator19
    {
        private int[,] array;

        public TW14Calculator19()
        {
            array = GenerateRandomMatrix(7);
        }
        public int[,] GenerateRandomMatrix(int size)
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
            int[] resultArray = new int[array.GetLength(1)];
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    resultArray[i] += array[i, j];
                }
            }
            int maxIndex = resultArray
                .Select((value, index) => new { Value = value, Index = index })
                .OrderByDescending(x => x.Value)
                .First()
                .Index;
            int[] resultResultArray = new int[array.GetLength(1)];
            for (int i = 0; i < array.GetLength(1); i++)
            {
                resultResultArray[i] = array[maxIndex, i];
            }
            int arrayLength = array.GetLength(0);
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);
            string modified = "Строка с наибольшей суммой:\n";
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