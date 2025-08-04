namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator15
    {
        private int[,] matrix;
        private int size;

        public TW12Calculator15()
        {
            Random random = new Random();
            size = random.Next(3, 6);
            matrix = new int[size, size];
        }

        public (string Original, string Modified) CalculateA()
        {
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (i + j == size - 1)
                    {
                        matrix[i, j] = 1;
                    }
                    else if (i + j < size - 1)
                    {
                        matrix[i, j] = 0;
                    }
                    else
                    {
                        matrix[i, j] = 2;
                    }
                }
            }

            string original = "Матрица, заполненная по диагонали:\n";
            original += MatrixToString(matrix);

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