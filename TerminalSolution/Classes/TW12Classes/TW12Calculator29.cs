using System.Text;

namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator29
    {
        private int[,] array;

        public TW12Calculator29()
        {
            array = new int[5, 5];
        }

        public (string Original, string Modified) CalculateA()
        {
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (i == 0 || i == 4 || (i == 1 || i == 3) && j != 2 || i == 2 && j != 1 && j != 3)
                    {
                        array[i, j] = 1;
                    }
                    else
                    {
                        array[i, j] = 0;
                    }
                }
            }

            string original = "Исходная матрица:\n";
            original += MatrixToString(array);

            return (original, "");
        }

        private string MatrixToString(int[,] matrix)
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

/*using System.Security.Cryptography;
using System.Text;

namespace TerminalSolution.Classes
{
    public class Calculator29()
    {
        private int[,] array = new int[5, 5];

        public string Calculate()
        {
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (i == 0 || i == 4 || ((i == 1 || i == 3) && j != 2) || (i == 2 && (j != 1 || j != 3)))
                    {
                        array[i, j] = 1;
                    }
                    else array[i, j] = 0;
                }
            }
            StringBuilder sb = new();

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    sb.Append(array[i, j]);
                    if (j < 4)
                    {
                        sb = sb.Append(",");
                    }
                }
            }
            return sb.ToString();
        }
    }
}*/