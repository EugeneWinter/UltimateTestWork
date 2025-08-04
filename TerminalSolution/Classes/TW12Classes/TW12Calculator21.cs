using System.Text;

namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator21
    {
        private int[,] array;
        private int size;

        public TW12Calculator21()
        {
            Random random = new Random();
            size = random.Next(3, 6);
            array = new int[size, size];
            InputArray();
        }

        private void InputArray()
        {
            Random random = new Random();
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    array[i, j] = random.Next(0, 100);
                }
            }
        }

        private void SortAntiDiagonal(int[,] arr)
        {
            int n = arr.GetLength(0);
            var antidiagonal = Enumerable.Range(0, n).Select(i => arr[i, n - 1 - i]).OrderBy(x => x).ToArray();
            for (int i = 0; i < n; i++)
            {
                arr[i, n - 1 - i] = antidiagonal[i];
            }
        }

        public (string Original, string Modified) CalculateA()
        {
            string original = "Исходная матрица:\n";
            original += MatrixToString(array);

            SortAntiDiagonal(array);

            string modified = "Матрица после сортировки побочной диагонали:\n";
            modified += MatrixToString(array);

            return (original, modified);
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
    public class Calculator21(int size)
    {
        private int[,] array = new int[size, size];
        Random random = new();
        public int[,] InputArray()
        {
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    array[i, j] = random.Next(0, 100);
                }
            }
            return array;
        }
        public void SortAntiDiagonal(int[,] arr)
        {
            int n = arr.GetLength(0);
            var antidiagonal = Enumerable.Range(0, n).Select(i => arr[i, n - 1 - i]).OrderBy(x => x).ToArray();
            for (int i = 0; i < n; i++)
            {
                arr[i, n - 1 - i] = antidiagonal[i];
            }
        }
        public string Calculate(int[,] array)
        {
            SortAntiDiagonal(array);
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);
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