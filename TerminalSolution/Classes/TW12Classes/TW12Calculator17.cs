namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator17
    {
        private int[,] array;
        private int rows;
        private int cols;

        public TW12Calculator17()
        {
            Random random = new Random();
            rows = random.Next(3, 6);
            cols = random.Next(3, 6);
            array = new int[rows, cols];
        }

        public (string Original, string Modified) CalculateA()
        {
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (i == 0 || j == 0)
                    {
                        array[i, j] = 1;
                    }
                    else
                    {
                        array[i, j] = array[i - 1, j] + array[i, j - 1];
                    }
                }
            }

            string original = "Исходная матрица:\n";
            original += MatrixToString(array);

            return (original, "");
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

/*    using System.Text;

    namespace TerminalSolution.Classes
    {
        public class Calculator17(int rows, int cols)
        {
            private int[,] array = new int[rows, cols];
            public string Calculate()
            {
                for (int i = 0; i < array.GetLength(0); i++)
                {
                    for (int j = 0; j < array.GetLength(1); j++)
                    {
                        if (i == 0 || j == 0)
                        {
                            array[i, j] = 1;
                        }
                        else
                        {
                            array[i, j] = array[i - 1, j] + array[i, j - 1];
                        }
                    }
                }
                StringBuilder sb = new();

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        sb.Append(array[i, j]);
                        if (j < cols - 1)
                        {
                            sb = sb.Append(",");
                        }
                    }
                }
                return sb.ToString();
            }
        }
    }*/