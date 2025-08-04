using System.Text;

namespace TerminalSolution.Classes.TW15Classes
{
    public class TW15Calculator23
    {
        private char[,] array;

        public TW15Calculator23()
        {
            array = GenerateRandomMatrix(3, 4);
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
            int q = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (char.IsDigit(array[i, j]))
                    {
                        q += 1;
                        array[i, j] = '!';
                    }
                }
            }
            string modified = "Полученная матрица:\n";
            modified += MatrixToString(array);
            modified += $"\nКол-во цифр: {q}";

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