using System.Text;

namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator27
    {
        private char[,] array;

        public TW15Calculator27()
        {
            array = GenerateRandomMatrix(5, 5);
        }
        private char[,] GenerateRandomMatrix(int rows, int cols)
        {
            Random random = new Random();
            char[,] matrix = new char[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = (char)random.Next(33, 127);
                }
            }
            return matrix;
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);

            int[,] resultArray = new int[5, 5];
            int maxItem = 0;
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    resultArray[i, j] = (int)array[i, j];
                    if (resultArray[i, j] > maxItem)
                    {
                        maxItem = resultArray[i, j];
                    }
                }
            }
            string modified = $"Самый большой по коду элемент: {maxItem}";
            return (original, modified);
        }

        private string MatrixToString(char[,] matrix)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    sb.Append($"{matrix[i, j],6}");
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}