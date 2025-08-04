using System.Text;

namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator22
    {
        private int[,] array;
        private int size;

        public TW12Calculator22()
        {
            Random random = new Random();
            size = random.Next(3, 6);
            array = new int[size, size];
        }

        public (string Original, string Modified) CalculateA()
        {
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (i == j)
                    {
                        array[i, j] = 1;
                    }
                    else if (j > i)
                    {
                        array[i, j] = 0;
                    }
                    else
                    {
                        array[i, j] = 2;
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

/*using System.Text;

namespace TerminalSolution.Classes
{
    public class Calculator22(int size)
    {
        private int[,] array = new int[size, size];
        public string Calculate()
        {
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (i == j)
                    {
                        array[i, j] = 1;
                    }
                    else if (j > i)
                    {
                        array[i, j] = 0;
                    } 
                    else array[i, j] = 2;
                }
            }
            StringBuilder sb = new();

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    sb.Append(array[i, j]);
                    if (j < size - 1)
                    {
                        sb = sb.Append(",");
                    }
                }
            }
            return sb.ToString();
        }
    }
}*/