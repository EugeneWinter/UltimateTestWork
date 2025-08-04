using System.Text;

namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator30
    {
        private char[,] array;

        public TW15Calculator30()
        {
            array = GenerateRandomMatrix(5, 7);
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
            int sum = 0;
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (char.IsDigit(array[i, j]))
                    {
                        sum += array[i, j];
                    }
                }
            }
            string modified = $"Сумма всех цифр матрицы = {sum}";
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