using System.Text;

namespace TerminalSolution.Classes.TW12Classes
{
    public class TW12Calculator20
    {
        private int[,] array;
        private int size;

        public TW12Calculator20()
        {
            Random random = new Random();
            size = random.Next(2, 5);
            array = new int[2 * size + 1, 2 * size + 1];
        }

        public (string Original, string Modified) CalculateA()
        {
            int top = 0, bottom = 2 * size, left = 0, right = 2 * size;
            int num = (2 * size + 1) * (2 * size + 1);

            while (top <= bottom && left <= right)
            {
                for (int i = left; i <= right; i++)
                {
                    array[top, i] = num--;
                }
                top++;

                for (int i = top; i <= bottom; i++)
                {
                    array[i, right] = num--;
                }
                right--;

                if (top <= bottom)
                {
                    for (int i = right; i >= left; i--)
                    {
                        array[bottom, i] = num--;
                    }
                    bottom--;
                }

                if (left <= right)
                {
                    for (int i = bottom; i >= top; i--)
                    {
                        array[i, left] = num--;
                    }
                    left++;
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

/*using System.Data;
using System.Text;

namespace TerminalSolution.Classes
{
    public class Calculator20(int size)
    {
        private int[,] array = new int[2 * size + 1, 2 * size + 1];

        public string Calculate()
        {
            int top = 0, bottom = size - 1, left = 0, right = size - 1;
            int num = size * size;
            while (top <= bottom && left <= right)
            {
                for (int i = left; i <= right; i++)
                {
                    array[top, i] = num--;
                }
                top++;
                for (int i = top; i <= bottom; i++)
                {
                    array[i, right] = num--;
                }
                right--;
                if (top <= bottom && left <= right)
                {
                    for (int i = right; i >= left; i--)
                    {
                        array[bottom, i] = num--;
                    }
                    bottom--;
                    for (int i = bottom; i >= top; i--)
                    {
                        array[i, left] = num--;
                    }
                    left++;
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