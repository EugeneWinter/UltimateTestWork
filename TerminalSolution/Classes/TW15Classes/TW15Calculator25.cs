using System.Text;

namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator25
    {
        private char[,] array;

        public TW15Calculator25()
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
        private char[,] SortMatrix(char[,] array)
        {
            char[] sortArray = new char[5];
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    sortArray[j] = array[i, j];
                }
                sortArray.Order();
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    array[i, j] = sortArray[j];
                }
            }
            return array;
        }
        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);

            string modified = "Полученная матрица:\n";
            modified += MatrixToString(SortMatrix(array));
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